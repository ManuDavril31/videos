Shader "Video01/StylizedPinkWater_URP"
{
    Properties
    {
        _ShallowColor ("Shallow Pink", Color) = (1.0, 0.56, 0.84, 1)
        _DeepColor ("Deep Magenta", Color) = (0.94, 0.22, 0.62, 1)
        _FoamColor ("Foam & Crest", Color) = (1.0, 0.88, 0.96, 1)
        _WaveSpeed ("Wave Speed", Float) = 1.6
        _WaveScale ("Wave Frequency", Float) = 0.22
        _WaveHeight ("Wave Height", Float) = 0.22
        _SpecularPower ("Specular Power", Float) = 48.0
        _FresnelPower ("Fresnel Power", Float) = 3.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos    : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float  waveHeight  : TEXCOORD2;
                float  fogFactor   : TEXCOORD3;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float4 _FoamColor;
                float  _WaveSpeed;
                float  _WaveScale;
                float  _WaveHeight;
                float  _SpecularPower;
                float  _FresnelPower;
            CBUFFER_END

            float EvalWave(float2 xz, float t)
            {
                float w1 = sin(xz.x * _WaveScale + t * _WaveSpeed) * cos(xz.y * (_WaveScale * 0.8) + t * (_WaveSpeed * 0.7));
                float w2 = sin((xz.x * 0.6 - xz.y * 0.9) * (_WaveScale * 1.45) - t * (_WaveSpeed * 1.25));
                return (w1 * 0.6 + w2 * 0.4) * _WaveHeight;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 wp = TransformObjectToWorld(IN.positionOS.xyz);
                float t = _Time.y;

                float h  = EvalWave(wp.xz, t);
                float hx = EvalWave(wp.xz + float2(0.35, 0.0), t);
                float hz = EvalWave(wp.xz + float2(0.0, 0.35), t);

                wp.y += h;

                float3 n = normalize(float3(h - hx, 0.35, h - hz));
                OUT.worldPos = wp;
                OUT.worldNormal = n;
                OUT.waveHeight = h;
                OUT.positionHCS = TransformWorldToHClip(wp);
                OUT.fogFactor = ComputeFogFactor(OUT.positionHCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y;
                float2 p = IN.worldPos.xz;

                // Dual animated caustic/ripple pattern
                float r1 = sin(p.x * 0.55 + t * 1.9 + sin(p.y * 0.35 + t));
                float r2 = cos(p.y * 0.48 - t * 1.5 + cos(p.x * 0.32 - t * 0.8));
                float ripple = saturate((r1 * r2 + 1.0) * 0.5);

                float3 N = normalize(IN.worldNormal + float3(r1 * 0.08, 0.0, r2 * 0.08));
                float3 V = normalize(GetWorldSpaceViewDir(IN.worldPos));

                Light mainLight = GetMainLight();
                float3 L = normalize(mainLight.direction);
                float3 H = normalize(L + V);

                float ndotl = saturate(dot(N, L)) * 0.55 + 0.45;
                float spec = pow(saturate(dot(N, H)), _SpecularPower) * 0.85;
                float fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);

                float heightMix = saturate(IN.waveHeight / max(0.01, _WaveHeight) * 0.5 + 0.5);
                float3 baseCol = lerp(_DeepColor.rgb, _ShallowColor.rgb, saturate(heightMix * 0.65 + ripple * 0.35));

                // Stylized foam highlights on wave crests and sharp ripples
                float foamMask = smoothstep(0.76, 0.92, ripple * 0.55 + heightMix * 0.55);
                float3 col = lerp(baseCol, _FoamColor.rgb, foamMask * 0.55);

                col = col * ndotl * mainLight.color + _FoamColor.rgb * (spec + fresnel * 0.28);
                col = MixFog(col, IN.fogFactor);
                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}
