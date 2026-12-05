// Stylised URP water for the basin, the chasms and the river. Ripples are gradient noise evaluated in world space, so no
// pattern repeats however wide the water is; octaves too fine for a pixel fade into roughness. The bed shows through, bent by
// the ripples and tinted by how much water lies over it (camera opaque and depth textures), the sky is mirrored by fresnel,
// the sun glints, and foam gathers along the shore. Drawn after the opaques and writes the finished colour.
Shader "HaulHop/Course Water"
{
    Properties
    {
        [Header(Body)]
        _Shallow ("Shallow", Color) = (0.17, 0.5, 0.46, 1)
        _Deep ("Deep", Color) = (0.015, 0.12, 0.15, 1)
        _DepthRange ("Depth to deep colour (m)", Float) = 3.5
        _Clarity ("Depth the bed fades out over (m)", Float) = 1.6

        [Header(Ripples)]
        _WaveLength ("Longest wave (m)", Float) = 16
        _WaveStrength ("Slope of the waves", Range(0, 0.5)) = 0.09
        _Speed ("Drift speed (m/s)", Float) = 0.7
        _Calm ("Calm patches", Range(0, 1)) = 0.6
        _Refraction ("Bending of the bed", Range(0, 0.1)) = 0.03

        [Header(Light)]
        _Reflection ("Sky reflection", Range(0, 1.5)) = 0.75
        _Glint ("Sun glint", Range(0, 8)) = 2.5

        [Header(Shore)]
        _FoamColor ("Foam", Color) = (0.9, 0.93, 0.88, 1)
        _FoamDepth ("Foam up to this depth (m)", Float) = 0.7
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Shallow;
                half4 _Deep;
                float _DepthRange;
                float _Clarity;
                float _WaveLength;
                half _WaveStrength;
                float _Speed;
                half _Calm;
                half _Refraction;
                half _Reflection;
                half _Glint;
                half4 _FoamColor;
                float _FoamDepth;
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

            float2 Gradient(float2 cell)
            {
                uint2 q = uint2(int2(cell)) * uint2(1597334673u, 3812015801u);
                uint n = (q.x ^ q.y) * 1597334673u;
                return float2(n & 0xffffu, n >> 16) / 32767.5 - 1.0;
            }

            // Value (x) and slope (yz) of gradient noise.
            float3 Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = p - i;
                float2 u = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
                float2 du = 30.0 * f * f * (f * (f - 2.0) + 1.0);
                float2 ga = Gradient(i), gb = Gradient(i + float2(1, 0)), gc = Gradient(i + float2(0, 1)), gd = Gradient(i + 1.0);
                float va = dot(ga, f), vb = dot(gb, f - float2(1, 0)), vc = dot(gc, f - float2(0, 1)), vd = dot(gd, f - 1.0);
                float k = va - vb - vc + vd;
                float value = va + u.x * (vb - va) + u.y * (vc - va) + u.x * u.y * k;
                float2 slope = ga + u.x * (gb - ga) + u.y * (gc - ga) + u.x * u.y * (ga - gb - gc + gd)
                             + du * (u.yx * k + float2(vb, vc) - va);
                return float3(value, slope);
            }

            // Adds one octave of waves running along heading (radians), longer across than along, drifting downwind.
            void Wave(inout float2 slope, inout half lost, float2 world, float length, float heading, half strength, float footprint)
            {
                half seen = saturate(2.0 - footprint * 5.0 / length);
                lost += strength * (1.0 - seen);
                if (seen <= 0) return;
                float2 along = float2(cos(heading), sin(heading));
                float2 across = float2(-along.y, along.x);
                float2 p = float2(dot(world, along) - _Time.y * _Speed * sqrt(length * 0.25), dot(world, across) * 0.55) / length;
                float2 d = Noise(p + heading * 17.0).yz;
                slope += (along * d.x + across * d.y * 0.55) * strength * seen;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 screen = GetNormalizedScreenSpaceUV(input.positionCS);
                float2 world = input.positionWS.xz;
                float footprint = max(length(ddx(world)), length(ddy(world)));
                float wavelength = max(_WaveLength, 0.5);

                // Wide patches of calmer and rougher water.
                half patch = saturate(Noise(world / 55.0 + _Time.y * 0.012).x * 1.6 + 0.5);
                half wind = lerp(1.0, patch, _Calm);

                float2 slope = 0;
                half lost = 0;
                Wave(slope, lost, world, wavelength, 0.35, _WaveStrength * 0.7, footprint);
                Wave(slope, lost, world, wavelength * 0.43, 1.25, _WaveStrength * lerp(0.5, 1.0, wind), footprint);
                Wave(slope, lost, world, wavelength * 0.17, -0.45, _WaveStrength * wind, footprint);
                Wave(slope, lost, world, wavelength * 0.065, 0.9, _WaveStrength * 0.8 * wind, footprint);

                half3 geometry = normalize(input.normalWS);
                bool top = geometry.y > 0.5;
                half3 normalWS = top ? normalize(half3(-slope.x, 1.0, -slope.y)) : geometry;
                half3 view = GetWorldSpaceNormalizeViewDir(input.positionWS);

                // How much water stands over the bed here, straight down.
                float3 bed = ComputeWorldSpacePosition(screen, SampleSceneDepth(screen), UNITY_MATRIX_I_VP);
                float depth = max(input.positionWS.y - bed.y, 0);

                float2 bent = screen + normalWS.xz * _Refraction * saturate(depth);
                float3 bentBed = ComputeWorldSpacePosition(bent, SampleSceneDepth(bent), UNITY_MATRIX_I_VP);
                // Never bend something that stands out of the water into it.
                if (bentBed.y > input.positionWS.y) { bent = screen; bentBed = bed; }
                float bentDepth = max(input.positionWS.y - bentBed.y, 0);

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light sun = GetMainLight(shadowCoord);
                half3 light = SampleSH(half3(0, 1, 0)) + sun.color * (sun.shadowAttenuation * saturate(sun.direction.y));

                half3 tint = lerp(_Shallow.rgb, _Deep.rgb, 1.0 - exp(-bentDepth / max(_DepthRange * 0.5, 0.01)));
                half3 body = tint * light;
                half through = exp(-bentDepth / max(_Clarity, 0.01));
                half3 bedColor = SampleSceneColor(bent) * lerp(half3(1, 1, 1), _Shallow.rgb * 2.0, saturate(bentDepth));
                half3 color = lerp(body, bedColor, through);

                // The mirrored ray stays well above the horizon: down there the sky cube holds ground and a white haze.
                half3 mirrored = reflect(-view, normalWS);
                mirrored.y = max(abs(mirrored.y), 0.2);
                half roughness = saturate(0.06 + lost * 1.6);
                half3 sky = GlossyEnvironmentReflection(normalize(mirrored), roughness, 1.0h);
                half facing = saturate(dot(normalWS, view));
                half fresnel = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
                color = lerp(color, sky, saturate(fresnel * _Reflection) * saturate(depth * 3.0));

                half3 halfway = SafeNormalize(sun.direction + view);
                half sharpness = lerp(500.0, 40.0, saturate(lost * 5.0));
                half glint = pow(saturate(dot(normalWS, halfway)), sharpness) * (sharpness / 500.0);
                color += sun.color * (glint * _Glint * sun.shadowAttenuation);

                // Foam: a broken rim where the water thins out, and a faint line that washes in towards it.
                float breakup = Noise(world * 0.9 + _Time.y * 0.25).x + Noise(world * 2.3 - _Time.y * 0.3).x * 0.6;
                half shore = 1.0 - saturate(depth / max(_FoamDepth, 0.01));
                half rim = smoothstep(0.55, 1.05, shore + breakup * 0.75);
                half wash = smoothstep(0.75, 0.95, sin(depth * 6.0 + _Time.y * 1.4 + breakup * 3.0)) * saturate(1.0 - depth / (_FoamDepth * 2.5)) * 0.5;
                // From far off the foam is thinner than a pixel and would draw a hard white outline round the water.
                half distant = lerp(1.0, 0.25, saturate(footprint * 4.0));
                half foam = top ? saturate(rim + wash) * saturate(depth * 6.0) * distant : 0;
                color = lerp(color, _FoamColor.rgb * light * 0.8, foam * _FoamColor.a);

                return half4(MixFog(color, InitializeInputDataFog(float4(input.positionWS, 1), input.fogFactor)), 1);
            }
            ENDHLSL
        }
    }
    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
