// The canyon terrain: five layers painted by the terrain's two control maps, each projected in world space from three sides,
// so the steep walls show unstretched rock with level strata. The builder gives each terrain its own copy of the material
// with its control maps. Drawn without terrain instancing (the vertices come with their normals).
Shader "HaulHop/Course Terrain"
{
    Properties
    {
        [HideInInspector] _Control0 ("Control 0 (layers 1-4)", 2D) = "red" {}
        [HideInInspector] _Control1 ("Control 1 (layer 5)", 2D) = "black" {}
        [HideInInspector] _AreaOrigin ("Terrain origin and size (x, z, width, length)", Vector) = (0, 0, 1, 1)

        [NoScaleOffset] _Albedo0 ("Sand colour", 2D) = "white" {}
        [NoScaleOffset] _Bump0 ("Sand normal", 2D) = "bump" {}
        [NoScaleOffset] _Mask0 ("Sand mask", 2D) = "white" {}
        _Tint0 ("Sand tint", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _Albedo1 ("Light rock colour", 2D) = "white" {}
        [NoScaleOffset] _Bump1 ("Light rock normal", 2D) = "bump" {}
        [NoScaleOffset] _Mask1 ("Light rock mask", 2D) = "white" {}
        _Tint1 ("Light rock tint", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _Albedo2 ("Mid rock colour", 2D) = "white" {}
        [NoScaleOffset] _Bump2 ("Mid rock normal", 2D) = "bump" {}
        [NoScaleOffset] _Mask2 ("Mid rock mask", 2D) = "white" {}
        _Tint2 ("Mid rock tint", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _Albedo3 ("Dark rock colour", 2D) = "white" {}
        [NoScaleOffset] _Bump3 ("Dark rock normal", 2D) = "bump" {}
        [NoScaleOffset] _Mask3 ("Dark rock mask", 2D) = "white" {}
        _Tint3 ("Dark rock tint", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _Albedo4 ("Road colour", 2D) = "white" {}
        [NoScaleOffset] _Bump4 ("Road normal", 2D) = "bump" {}
        [NoScaleOffset] _Mask4 ("Road mask", 2D) = "white" {}
        _Tint4 ("Road tint", Color) = (1, 1, 1, 1)

        _TileSizes ("Tile sizes of layers 1-4 (m)", Vector) = (6, 9, 12, 11)
        _RoadTileSize ("Tile size of the road (m)", Float) = 5
        _NormalStrength ("Normal strength", Range(0, 2)) = 1
        _Smoothness ("Smoothness scale", Range(0, 1)) = 0.35
        _Macro ("Large scale variation", Range(0, 1)) = 0.4
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry-100" "TerrainCompatible" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"
        #include "CourseProjection.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _AreaOrigin;
            half4 _Tint0;
            half4 _Tint1;
            half4 _Tint2;
            half4 _Tint3;
            half4 _Tint4;
            float4 _TileSizes;
            float _RoadTileSize;
            half _NormalStrength;
            half _Smoothness;
            half _Macro;
        CBUFFER_END

        TEXTURE2D(_Control0); SAMPLER(sampler_linear_clamp);
        TEXTURE2D(_Control1);
        TEXTURE2D(_Albedo0); TEXTURE2D(_Bump0); TEXTURE2D(_Mask0);
        TEXTURE2D(_Albedo1); TEXTURE2D(_Bump1); TEXTURE2D(_Mask1);
        TEXTURE2D(_Albedo2); TEXTURE2D(_Bump2); TEXTURE2D(_Mask2);
        TEXTURE2D(_Albedo3); TEXTURE2D(_Bump3); TEXTURE2D(_Mask3);
        TEXTURE2D(_Albedo4); TEXTURE2D(_Bump4); TEXTURE2D(_Mask4);
        SAMPLER(sampler_Albedo0);

        struct TerrainSurface
        {
            half3 albedo;
            half3 normalWS;
            half occlusion;
            half smoothness;
        };

        struct LayerInput
        {
            float3 p;
            float3 dx;
            float3 dy;
            float3 normal;
            half3 weights;
        };

        half4 Plane(TEXTURE2D(map), float2 uv, float2 dx, float2 dy)
        {
            return SAMPLE_TEXTURE2D_GRAD(map, sampler_Albedo0, uv, dx, dy);
        }

        half4 Sides(TEXTURE2D(map), LayerInput i, float scale)
        {
            float3 p = i.p * scale, dx = i.dx * scale, dy = i.dy * scale;
            return Plane(map, p.zy, dx.zy, dy.zy) * i.weights.x
                 + Plane(map, p.xz, dx.xz, dy.xz) * i.weights.y
                 + Plane(map, p.xy, dx.xy, dy.xy) * i.weights.z;
        }

        half3 SidesNormal(TEXTURE2D(map), LayerInput i, float scale)
        {
            float3 p = i.p * scale, dx = i.dx * scale, dy = i.dy * scale;
            half3 x = UnpackNormalScale(Plane(map, p.zy, dx.zy, dy.zy), _NormalStrength);
            half3 y = UnpackNormalScale(Plane(map, p.xz, dx.xz, dy.xz), _NormalStrength);
            half3 z = UnpackNormalScale(Plane(map, p.xy, dx.xy, dy.xy), _NormalStrength);
            x = half3(x.xy + i.normal.zy, abs(x.z) * i.normal.x);
            y = half3(y.xy + i.normal.xz, abs(y.z) * i.normal.y);
            z = half3(z.xy + i.normal.xy, abs(z.z) * i.normal.z);
            return normalize(x.zyx * i.weights.x + y.xzy * i.weights.y + z.xyz * i.weights.z);
        }

        void AddLayer(inout TerrainSurface s, TEXTURE2D(albedo), TEXTURE2D(bump), TEXTURE2D(mask), half3 tint, float tile, half weight, LayerInput i)
        {
            if (weight < 0.005) return;
            float scale = 1.0 / max(tile, 0.01);
            half3 colour = Sides(albedo, i, scale).rgb;
            // The same map far larger, as a brightness wobble that breaks up the repetition.
            half wide = Luminance(Sides(albedo, i, scale * 0.137).rgb);
            half average = Luminance(SAMPLE_TEXTURE2D_LOD(albedo, sampler_Albedo0, float2(0.5, 0.5), 16).rgb);
            colour *= lerp(1.0h, clamp(wide / max(average, 0.01h), 0.6h, 1.4h), _Macro);
            half4 m = Sides(mask, i, scale);
            s.albedo += colour * tint * weight;
            s.normalWS += SidesNormal(bump, i, scale) * weight;
            s.occlusion += m.g * weight;
            s.smoothness += m.a * weight;
        }

        TerrainSurface SampleTerrain(float3 positionWS, float3 normalWS)
        {
            normalWS = normalize(normalWS);
            float2 uv = (positionWS.xz - _AreaOrigin.xy) / _AreaOrigin.zw;
            half4 first = SAMPLE_TEXTURE2D(_Control0, sampler_linear_clamp, uv);
            half road = SAMPLE_TEXTURE2D(_Control1, sampler_linear_clamp, uv).r;
            half total = max(dot(first, 1) + road, 0.001h);
            first /= total;
            road /= total;

            // The control maps are painted from above and smear into upright streaks on a wall, so which of the two lighter
            // rocks shows is decided here instead, as level strata by world height.
            half steep = smoothstep(0.8, 0.45, normalWS.y);
            half smeared = first.a * steep * 0.8;
            first.a -= smeared;
            half rock = first.g + first.b + smeared;
            float h = positionWS.y + sin(positionWS.x * 0.07) * 0.9 + sin(positionWS.z * 0.053 + 1.3) * 0.9
                    + sin(positionWS.x * 0.31 + positionWS.z * 0.23) * 0.25;
            half light = smoothstep(-0.9, 0.9, sin(h * 1.05) + sin(h * 0.43 + 1.7) * 0.8 + sin(h * 2.9) * 0.25);
            light = 0.15 + 0.65 * light;
            first.g = rock * light;
            first.b = rock - first.g;

            LayerInput i;
            i.p = positionWS;
            i.dx = ddx(positionWS);
            i.dy = ddy(positionWS);
            i.normal = normalWS;
            // The projection follows the triangle's own slope: the smoothed vertex normal at the foot of a wall still points
            // half upwards, and projecting from above there drags the texture into streaks down the face.
            float3 face = normalize(cross(i.dy, i.dx));
            face *= dot(face, normalWS) < 0 ? -1 : 1;
            i.weights = TriplanarWeights(normalize(lerp(normalWS, face, 0.75)));

            TerrainSurface s = (TerrainSurface)0;
            AddLayer(s, _Albedo0, _Bump0, _Mask0, _Tint0.rgb, _TileSizes.x, first.r, i);
            AddLayer(s, _Albedo1, _Bump1, _Mask1, _Tint1.rgb, _TileSizes.y, first.g, i);
            AddLayer(s, _Albedo2, _Bump2, _Mask2, _Tint2.rgb, _TileSizes.z, first.b, i);
            AddLayer(s, _Albedo3, _Bump3, _Mask3, _Tint3.rgb, _TileSizes.w, first.a, i);
            AddLayer(s, _Albedo4, _Bump4, _Mask4, _Tint4.rgb, _RoadTileSize, road, i);
            s.normalWS = normalize(s.normalWS + normalWS * 0.001);
            return s;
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

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half fogFactor : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                TerrainSurface s = SampleTerrain(input.positionWS, input.normalWS);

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
                surface.occlusion = s.occlusion;
                surface.smoothness = s.smoothness * _Smoothness;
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
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDirection = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirection = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirection)));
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

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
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

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            // The geometry normal is enough for ambient occlusion and spares the five layers in this pass.
            half4 Frag(Varyings input) : SV_Target
            {
                return half4(NormalizeNormalPerPixel(input.normalWS), 0);
            }
            ENDHLSL
        }
    }
    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
