// Stylised URP water for the chasms and the river: two ripple normal maps drifting over each other in world space, colour and
// opacity by how deep the bed is behind the surface (camera depth texture), sky reflection and sun glint from URP's PBR.
Shader "HaulHop/Course Water"
{
    Properties
    {
        [NoScaleOffset][Normal] _BumpMap ("Ripple normal", 2D) = "bump" {}
        _ShallowColor ("Shallow", Color) = (0.36, 0.62, 0.6, 0.55)
        _DeepColor ("Deep", Color) = (0.06, 0.22, 0.26, 0.95)
        _DepthRange ("Depth to deep (m)", Float) = 3
        _TileSize ("Ripple tile size (m)", Float) = 7
        _Speed ("Drift speed (m/s)", Float) = 0.6
        _NormalStrength ("Ripple strength", Range(0, 2)) = 0.6
        _Smoothness ("Smoothness", Range(0, 1)) = 0.9
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _DeepColor;
                float _DepthRange;
                float _TileSize;
                float _Speed;
                half _NormalStrength;
                half _Smoothness;
            CBUFFER_END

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
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half3 Ripple(float2 uv)
            {
                return UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _NormalStrength);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 world = input.positionWS.xz / max(_TileSize, 0.01);
                float drift = _Time.y * _Speed / max(_TileSize, 0.01);
                half3 a = Ripple(world + float2(drift, drift * 0.4));
                half3 b = Ripple(world * 1.7 + float2(-drift * 0.8, drift * 1.1));
                half3 geometry = normalize(input.normalWS);
                half3 normalWS = geometry.y > 0.5
                    ? normalize(half3(a.x + b.x, a.z * b.z, a.y + b.y))
                    : geometry;

                float2 screen = GetNormalizedScreenSpaceUV(input.positionCS);
                float bed = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
                float surfaceDepth = LinearEyeDepth(input.positionCS.z, _ZBufferParams);
                half deep = saturate((bed - surfaceDepth) / max(_DepthRange, 0.01));
                half4 tint = lerp(_ShallowColor, _DeepColor, deep);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.positionCS = input.positionCS;
                inputData.normalWS = normalWS;
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1), input.fogFactor);
                inputData.bakedGI = SampleSH(normalWS);
                inputData.normalizedScreenSpaceUV = screen;
                inputData.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = tint.rgb;
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                surface.normalTS = half3(0, 0, 1);
                surface.alpha = tint.a;

                half4 color = UniversalFragmentPBR(inputData, surface);
                half fresnel = pow(1 - saturate(dot(normalWS, inputData.viewDirectionWS)), 4);
                color.a = saturate(tint.a + fresnel * 0.5);
                color.rgb = MixFog(color.rgb, inputData.fogCoord);
                return color;
            }
            ENDHLSL
        }
    }
    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
