// Conveyor Sushi Restaurant - liquid surfaces (green tea, soy sauce, sink water, miso soup, tezu water).
// Unlit transparent: the colour deepens where you look straight down into it (more liquid in the line of sight)
// and the surface reflects the fake shop ceiling with gentle moving ripples and a light highlight.
Shader "Conveyor Sushi/Liquid"
{
    Properties
    {
        _ShallowColor ("Colour at the Edge", Color) = (0.55, 0.62, 0.25, 0.55)
        _DeepColor ("Colour Looking Down", Color) = (0.32, 0.4, 0.08, 0.92)
        _Reflection ("Reflection", Range(0, 2)) = 0.7
        _RippleScale ("Ripple Scale (per metre)", Range(1, 200)) = 60
        _RippleStrength ("Ripple Strength", Range(0, 0.5)) = 0.12
        _RippleSpeed ("Ripple Speed", Range(0, 3)) = 0.6
        _Highlight ("Highlight", Range(0, 4)) = 1.5
        _Scum ("Surface Film (miso, oil)", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "CSR_Common.cginc"

            fixed4 _ShallowColor, _DeepColor;
            float _Reflection, _RippleScale, _RippleStrength, _RippleSpeed, _Highlight, _Scum;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 wpos : TEXCOORD0;
                float3 wnrm : TEXCOORD1;
                float3 opos : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wnrm = UnityObjectToWorldNormal(v.normal);
                o.opos = v.vertex.xyz;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.wnrm);
                // ripples: two drifting noise layers, sampled in object space so a cup carried on a tray keeps its pattern
                float2 p = i.opos.xz * _RippleScale;
                float t = CSR_Time() * _RippleSpeed;
                float e = 0.15;
                float h0 = CSR_Noise(p + t) + CSR_Noise(p * 1.7 - t * 0.8);
                float hx = CSR_Noise(p + float2(e, 0) + t) + CSR_Noise((p + float2(e, 0)) * 1.7 - t * 0.8);
                float hz = CSR_Noise(p + float2(0, e) + t) + CSR_Noise((p + float2(0, e)) * 1.7 - t * 0.8);
                float3 bump = float3(h0 - hx, 0, h0 - hz) * _RippleStrength / e;
                n = normalize(n + mul((float3x3)unity_ObjectToWorld, bump));

                float3 v = normalize(_WorldSpaceCameraPos - i.wpos);
                float ndv = saturate(dot(n, v));
                float fres = 0.02 + 0.98 * pow(1.0 - ndv, 5.0);
                float4 body = lerp(_ShallowColor, _DeepColor, ndv);
                float film = smoothstep(0.45, 0.8, CSR_Fbm(i.opos.xz * 140.0 + t * 0.05)) * _Scum;
                body.rgb = lerp(body.rgb, body.rgb * 1.5 + 0.08, film);
                body.rgb *= CSR_RoomLightColor() * 0.85 + 0.15;

                float3 r = reflect(-v, n);
                float3 env = CSR_RoomReflection(r, 0.5) * _Reflection;
                float hl = pow(saturate(dot(r, normalize(float3(0.15, 1.0, 0.1)))), 180.0) * _Highlight;
                float3 col = lerp(body.rgb, env, fres) + CSR_RoomLightColor() * hl;
                float a = saturate(body.a + fres * 0.6 + hl);
                fixed4 c = fixed4(col, a);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback Off
}
