// Conveyor Sushi Restaurant - lit paper (chochin lanterns, paper lamp shades).
// Unlit: the paper glows from a bulb inside - brightest across the middle band, darker towards the top and bottom
// caps - with thin bamboo ribs showing through as darker rings, paper fibres, and the printed lettering on top.
// UV v runs from the bottom cap (0) to the top cap (1) like the pack's lathe models.
Shader "Conveyor Sushi/Paper Lantern"
{
    Properties
    {
        _MainTex ("Print (lettering on paper)", 2D) = "white" {}
        _PaperColor ("Paper Colour", Color) = (0.95, 0.3, 0.18, 1)
        _GlowColor ("Bulb Colour", Color) = (1, 0.78, 0.5, 1)
        _Glow ("Glow (0 = switched off)", Range(0, 4)) = 1.6
        _Ribs ("Ribs", Range(0, 60)) = 22
        _RibDarkness ("Rib Darkness", Range(0, 1)) = 0.45
        _Fibres ("Paper Fibres", Range(0, 1)) = 0.3
        _UseRect ("Print Area In Atlas (u0, v0, u1, v1)", Vector) = (0, 0, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }
        Pass
        {
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "CSR_Common.cginc"

            sampler2D _MainTex;
            fixed4 _PaperColor, _GlowColor;
            float _Glow, _Ribs, _RibDarkness, _Fibres;
            float4 _UseRect;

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
                o.uv = v.uv;
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wnrm = UnityObjectToWorldNormal(v.normal);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 print = tex2D(_MainTex, i.uv).rgb;
                // position inside the print area (0..1 bottom to top)
                float2 local = (i.uv - _UseRect.xy) / max(_UseRect.zw - _UseRect.xy, 1e-4);
                float h = saturate(local.y);
                // glow through the paper: strong in the bulge, weaker near the caps
                float band = sin(h * UNITY_PI);
                band = band * band;
                float3 v = normalize(_WorldSpaceCameraPos - i.wpos);
                float ndv = saturate(dot(normalize(i.wnrm), v));
                // looking through the edge of the lantern you see more paper -> denser, warmer
                float thick = lerp(1.25, 0.9, ndv);
                float rib = 1.0 - _RibDarkness * pow(abs(sin(h * _Ribs * UNITY_PI)), 18.0);
                float fib = 1.0 - _Fibres * 0.25 + _Fibres * 0.25 * CSR_Fbm(float2(local.x * 90.0, h * 30.0));
                float3 paper = _PaperColor.rgb * fib * rib;
                float3 lit = paper * _GlowColor.rgb * (0.25 + band * 1.1) * thick * _Glow;
                float3 unlit = paper * CSR_RoomAmbientColor() * 1.6;
                float3 col = (lit + unlit) * print;
                fixed4 c = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback "Unlit/Texture"
}
