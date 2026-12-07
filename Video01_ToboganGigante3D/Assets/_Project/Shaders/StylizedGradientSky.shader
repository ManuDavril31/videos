Shader "Video01/StylizedGradientSky"
{
    Properties
    {
        _TopColor ("Zenith Blue", Color) = (0.14, 0.54, 0.98, 1)
        _MidColor ("Mid Sky Blue", Color) = (0.42, 0.80, 1.0, 1)
        _HorizonColor ("Horizon Pastel", Color) = (0.94, 0.96, 1.0, 1)
        _GroundColor ("Below Horizon Pink", Color) = (0.98, 0.68, 0.86, 1)
        _SunColor ("Sun Glow", Color) = (1.0, 0.97, 0.82, 1)
        _CloudColor ("Cloud Color", Color) = (1.0, 1.0, 1.0, 1)
        _CloudSpeed ("Cloud Drift Speed", Float) = 0.015
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            fixed4 _TopColor, _MidColor, _HorizonColor, _GroundColor, _SunColor, _CloudColor;
            float _CloudSpeed;

            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453123);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float v = 0.0;
                float a = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    v += a * noise(p);
                    p *= 2.05;
                    a *= 0.5;
                }
                return v;
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float y = d.y;

                fixed3 col;
                if (y >= 0.0)
                {
                    fixed3 low = lerp(_HorizonColor.rgb, _MidColor.rgb, smoothstep(0.0, 0.25, y));
                    col = lerp(low, _TopColor.rgb, smoothstep(0.22, 0.78, y));

                    // Stylized fluffy clouds drifting across upper sky
                    float2 cloudUV = d.xz / (y + 0.28) * 1.4 + float2(_Time.y * _CloudSpeed, _Time.y * _CloudSpeed * 0.35);
                    float c = fbm(cloudUV);
                    float cloudMask = smoothstep(0.56, 0.74, c) * smoothstep(0.04, 0.22, y) * smoothstep(0.88, 0.45, y);
                    col = lerp(col, _CloudColor.rgb, cloudMask * 0.72);
                }
                else
                {
                    col = lerp(_HorizonColor.rgb, _GroundColor.rgb, smoothstep(0.0, -0.35, y));
                }

                // Warm sun halo
                float3 sunDir = normalize(_WorldSpaceLightPos0.xyz);
                float sunDot = saturate(dot(d, sunDir));
                col += _SunColor.rgb * (pow(sunDot, 220.0) * 0.9 + pow(sunDot, 12.0) * 0.18);

                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
}
