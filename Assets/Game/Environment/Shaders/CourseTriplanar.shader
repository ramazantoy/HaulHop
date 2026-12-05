// URP lit surface textured in world space from three sides, for the course's scaled boxes: textures keep their real size and
// run across neighbouring pieces without seams. Upward faces can take a second layer (dust on top of a rock block).
// Mask maps are R metallic, G occlusion, A smoothness.
Shader "HaulHop/Course Triplanar"
{
    Properties
    {
        [Header(Surface)]
        [NoScaleOffset] _BaseMap ("Base colour", 2D) = "white" {}
        [NoScaleOffset][Normal] _BumpMap ("Normal", 2D) = "bump" {}
        [NoScaleOffset] _MaskMap ("Mask (R metal, G AO, A smooth)", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Saturation ("Saturation", Range(0, 2)) = 1
        _TileSize ("Tile size (m)", Float) = 4
        _NormalStrength ("Normal strength", Range(0, 2)) = 1
        _Smoothness ("Smoothness scale", Range(0, 1)) = 1
        _Metallic ("Metallic scale", Range(0, 1)) = 0
        _Macro ("Large scale variation", Range(0, 1)) = 0.35

        [Header(Road track)]
        [Toggle(_TRACK)] _UseTrack ("Driven strip down the middle of the box", Float) = 0
        [NoScaleOffset] _TrackMap ("Track colour", 2D) = "white" {}
        [NoScaleOffset][Normal] _TrackBumpMap ("Track normal", 2D) = "bump" {}
        [NoScaleOffset] _TrackMaskMap ("Track mask", 2D) = "white" {}
        _TrackColor ("Track tint", Color) = (1, 1, 1, 1)
        _TrackTileSize ("Track tile size (m)", Float) = 5

        [Header(Top layer)]
        [Toggle(_TOPLAYER)] _UseTop ("Cover upward faces", Float) = 0
        [NoScaleOffset] _TopMap ("Top colour", 2D) = "white" {}
        [NoScaleOffset][Normal] _TopBumpMap ("Top normal", 2D) = "bump" {}
        [NoScaleOffset] _TopMaskMap ("Top mask", 2D) = "white" {}
        _TopColor ("Top tint", Color) = (1, 1, 1, 1)
        _TopTileSize ("Top tile size (m)", Float) = 4
        _TopStart ("Starts at upwardness", Range(0, 1)) = 0.7
        _TopBlend ("Blend width", Range(0.01, 0.5)) = 0.15
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _TopColor;
            half _Saturation;
            float _TileSize;
            half _NormalStrength;
            half _Smoothness;
            half _Metallic;
            half _Macro;
            float _TopTileSize;
            half _TopStart;
            half _TopBlend;
            half4 _TrackColor;
            float _TrackTileSize;
        CBUFFER_END

        #include "CourseProjection.hlsl"

        TEXTURE2D(_MaskMap);
        TEXTURE2D(_TopMap);
        TEXTURE2D(_TopBumpMap);
        TEXTURE2D(_TopMaskMap);
        TEXTURE2D(_TrackMap);
        TEXTURE2D(_TrackBumpMap);
        TEXTURE2D(_TrackMaskMap);

        struct TriplanarSample
        {
            half3 albedo;
            half3 normalWS;
            half4 mask;
        };

        TriplanarSample SampleCourse(float3 positionWS, float3 normalWS)
        {
            normalWS = normalize(normalWS);
            half3 weights = TriplanarWeights(normalWS);
            float3 p = positionWS / max(_TileSize, 0.01);

            TriplanarSample s;
            s.albedo = Triplanar(TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap), p.zy, p.xz, p.xy, weights).rgb;
            // The same map far larger, as a brightness wobble that breaks up the repetition.
            float3 q = p * 0.137 + 0.31;
            half wide = Luminance(Triplanar(TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap), q.zy, q.xz, q.xy, weights).rgb);
            half average = Luminance(SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(0.5, 0.5), 16).rgb);
            s.albedo *= lerp(1.0h, clamp(wide / max(average, 0.01h), 0.6h, 1.4h), _Macro);
            s.albedo *= _BaseColor.rgb;
            s.mask = Triplanar(TEXTURE2D_ARGS(_MaskMap, sampler_BaseMap), p.zy, p.xz, p.xy, weights);
            s.normalWS = TriplanarNormal(TEXTURE2D_ARGS(_BumpMap, sampler_BumpMap), p.zy, p.xz, p.xy, normalWS, weights, _NormalStrength);

            #if defined(_TOPLAYER)
            float2 top = positionWS.xz / max(_TopTileSize, 0.01);
            half cover = smoothstep(_TopStart - _TopBlend, _TopStart + _TopBlend, s.normalWS.y);
            half3 topAlbedo = SAMPLE_TEXTURE2D(_TopMap, sampler_BaseMap, top).rgb * _TopColor.rgb;
            half4 topMask = SAMPLE_TEXTURE2D(_TopMaskMap, sampler_BaseMap, top);
            half3 topNormal = UnpackNormalScale(SAMPLE_TEXTURE2D(_TopBumpMap, sampler_BumpMap, top), _NormalStrength);
            topNormal = normalize(half3(topNormal.x + normalWS.x, abs(topNormal.z) * normalWS.y, topNormal.y + normalWS.z));
            s.albedo = lerp(s.albedo, topAlbedo, cover);
            s.mask = lerp(s.mask, topMask, cover);
            s.normalWS = normalize(lerp(s.normalWS, topNormal, cover));
            #endif

            s.albedo = max(0.0h, lerp(Luminance(s.albedo).xxx, s.albedo, _Saturation));
            return s;
        }

        // The same band the terrain paints down the road (5 m to each side, fading over 3 m, ragged), laid on a floor slab.
        // lateral is the distance from the slab's middle line in metres.
        void ApplyTrack(inout TriplanarSample s, float3 positionWS, float3 normalWS, float lateral)
        {
            float wander = sin(positionWS.x * 0.47 + positionWS.z * 0.29) * 0.5 + sin(positionWS.z * 0.83 - positionWS.x * 0.61) * 0.3;
            half cover = (1.0 - smoothstep(0.0, 1.0, (abs(lateral) + wander - 5.0) / 3.0)) * saturate(normalWS.y * 4.0 - 3.0);
            float2 uv = positionWS.xz / max(_TrackTileSize, 0.01);
            half3 albedo = SAMPLE_TEXTURE2D(_TrackMap, sampler_BaseMap, uv).rgb * _TrackColor.rgb;
            half4 mask = SAMPLE_TEXTURE2D(_TrackMaskMap, sampler_BaseMap, uv);
            half3 normal = UnpackNormalScale(SAMPLE_TEXTURE2D(_TrackBumpMap, sampler_BumpMap, uv), _NormalStrength);
            normal = normalize(half3(normal.x, abs(normal.z), normal.y));
            s.albedo = lerp(s.albedo, albedo, cover);
            s.mask = lerp(s.mask, mask, cover);
            s.normalWS = normalize(lerp(s.normalWS, normal, cover));
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _TOPLAYER
            #pragma shader_feature_local _TRACK

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half fogFactor : TEXCOORD2;
                float lateral : TEXCOORD3;
                float below : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                float3 across = float3(UNITY_MATRIX_M._m00, UNITY_MATRIX_M._m10, UNITY_MATRIX_M._m20);
                output.lateral = input.positionOS.x * length(across);
                float3 upright = float3(UNITY_MATRIX_M._m01, UNITY_MATRIX_M._m11, UNITY_MATRIX_M._m21);
                output.below = (0.5 - input.positionOS.y) * length(upright);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 geometry = normalize(input.normalWS);
                #if defined(_TRACK)
                // The terrain meets a floor slab a hair below its top. That sliver of the slab's side is drawn as floor, or it
                // shows as a dark line across the road.
                if (input.below < 0.05 && geometry.y < 0.5) geometry = float3(0, 1, 0);
                #endif
                TriplanarSample s = SampleCourse(input.positionWS, geometry);
                #if defined(_TRACK)
                ApplyTrack(s, input.positionWS, geometry, input.lateral);
                #endif

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.positionCS = input.positionCS;
                inputData.normalWS = s.normalWS;
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1), input.fogFactor);
                inputData.bakedGI = SampleSH(s.normalWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = s.albedo;
                surface.metallic = s.mask.r * _Metallic;
                surface.occlusion = s.mask.g;
                surface.smoothness = s.mask.a * _Smoothness;
                surface.normalTS = half3(0, 0, 1);
                surface.alpha = 1;

                half4 color = UniversalFragmentPBR(inputData, surface);
                color.rgb = MixFog(color.rgb, inputData.fogCoord);
                return color;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDirection = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirection = _LightDirection;
                #endif
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirection));
                return ApplyShadowClamping(positionCS);
            }

            half4 Frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return TransformObjectToHClip(input.positionOS.xyz);
            }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _TOPLAYER
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                TriplanarSample s = SampleCourse(input.positionWS, input.normalWS);
                return half4(NormalizeNormalPerPixel(s.normalWS), 0);
            }
            ENDHLSL
        }
    }
    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
