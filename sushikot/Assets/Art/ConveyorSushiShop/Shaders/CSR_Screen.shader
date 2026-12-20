// Conveyor Sushi Restaurant - LCD screens (ordering tablets, kitchen order monitors, self checkout, kiosks).
// Unlit: the screen image is emitted at a fixed brightness (so room lights don't wash it out), with an LCD pixel
// grid that appears only up close, a slight dimming at steep viewing angles and a glossy cover-glass reflection.
Shader "Conveyor Sushi/Screen"
{
    Properties
    {
        _MainTex ("Screen Image", 2D) = "white" {}
        _Brightness ("Brightness", Range(0, 3)) = 0.85
        _Contrast ("Contrast", Range(0.5, 1.5)) = 1.0
        _BlackLevel ("Black Level", Range(0, 0.2)) = 0.03
        _PixelDensity ("LCD Pixels (per UV unit)", Float) = 2048
        _AngleFalloff ("Viewing Angle Dimming", Range(0, 1)) = 0.35
        _Gloss ("Cover Glass Reflection", Range(0, 1)) = 0.25
        _Flicker ("Refresh Flicker", Range(0, 0.1)) = 0.012
    }
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "CSR_Common.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Brightness, _Contrast, _BlackLevel, _PixelDensity, _AngleFalloff, _Gloss, _Flicker;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 wpos : TEXCOORD1;
                float3 wnrm : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wnrm = UnityObjectToWorldNormal(v.normal);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 img = tex2D(_MainTex, i.uv).rgb;
                img = saturate((img - 0.5) * _Contrast + 0.5);
                // LCD sub-pixel stripes (R | G | B) and the dark gaps between pixels; faded out when a pixel is
                // smaller than a screen pixel so distant screens don't shimmer
                float2 px = i.uv * _PixelDensity;
                float2 w = fwidth(px);
                float near = saturate(1.0 - max(w.x, w.y) * 1.5);
                float sub = frac(px.x) * 3.0;
                float3 mask = float3(sub < 1.0, sub >= 1.0 && sub < 2.0, sub >= 2.0) * 0.75 + 0.45;
                float gap = smoothstep(0.0, 0.12, frac(px.y)) * smoothstep(1.0, 0.88, frac(px.y));
                img *= lerp(1.0, mask * lerp(0.7, 1.0, gap), near);

                float3 n = normalize(i.wnrm);
                float3 v = normalize(_WorldSpaceCameraPos - i.wpos);
                float ndv = saturate(dot(n, v));
                float angle = lerp(1.0, ndv, _AngleFalloff);
                float flick = 1.0 - _Flicker * (0.5 + 0.5 * sin(CSR_Time() * 61.0 + i.wpos.x * 3.0));
                float3 col = (img * (1.0 - _BlackLevel) + _BlackLevel) * _Brightness * angle * flick;

                float fres = 0.03 + 0.97 * pow(1.0 - ndv, 5.0);
                float3 r = reflect(-v, n);
                col += CSR_RoomReflection(r, 0.5) * fres * _Gloss;
                fixed4 c = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback "Unlit/Texture"
}
