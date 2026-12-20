// Conveyor Sushi Restaurant - rising steam (rice cookers, soup, hot tea).
// Put it on a flat card whose pivot is at the bottom centre (CSR_Fx_Steam prefab). The card turns around its own
// vertical axis to face the camera in the vertex shader, and drifting noise makes wisps that rise and fade out.
Shader "Conveyor Sushi/Steam"
{
    Properties
    {
        _Color ("Colour (alpha = density)", Color) = (1, 1, 1, 0.35)
        _Speed ("Rise Speed", Range(0, 2)) = 0.35
        _Scale ("Wisp Scale", Range(0.5, 10)) = 3
        _Swirl ("Swirl", Range(0, 2)) = 0.6
        _NearFade ("Fade Near Camera (m)", Range(0, 1)) = 0.25
        _Seed ("Seed", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "CSR_Common.cginc"

            fixed4 _Color;
            float _Speed, _Scale, _Swirl, _NearFade, _Seed;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 wpos : TEXCOORD1;
                float seed : TEXCOORD2;
                UNITY_FOG_COORDS(3)
            };

            v2f vert(appdata v)
            {
                v2f o;
                // cylindrical billboard: keep the card upright, turn it around the object's Y axis towards the camera
                float3 origin = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
                float3 up = normalize(mul((float3x3)unity_ObjectToWorld, float3(0, 1, 0)));
                float sx = length(mul((float3x3)unity_ObjectToWorld, float3(1, 0, 0)));
                float sy = length(mul((float3x3)unity_ObjectToWorld, float3(0, 1, 0)));
                float3 toCam = _WorldSpaceCameraPos - origin;
                float3 side = normalize(cross(up, toCam) + float3(1e-5, 0, 0));
                float3 w = origin + side * v.vertex.x * sx + up * v.vertex.y * sy;
                o.pos = mul(UNITY_MATRIX_VP, float4(w, 1));
                o.uv = v.uv;
                o.wpos = w;
                o.seed = _Seed + origin.x * 7.31 + origin.z * 3.17;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = CSR_Time() * _Speed;
                float2 uv = i.uv;
                // wisps drift up, sway sideways more as they rise, and break up
                float sway = sin(uv.y * 5.0 - t * 2.3 + i.seed) * 0.08 * _Swirl * uv.y;
                float2 p = float2((uv.x - 0.5 + sway) * _Scale, uv.y * _Scale * 1.6 - t * 2.0);
                float n = CSR_Fbm(p + i.seed) * 1.2 - 0.25;
                n *= CSR_Fbm(p * 0.5 + float2(3.1, -t * 0.4) + i.seed * 0.5) * 1.6;
                // shape: narrow at the bottom, widening and thinning out towards the top, soft side edges
                float width = lerp(0.18, 0.5, uv.y);
                float side = saturate(1.0 - abs(uv.x - 0.5 + sway) / width);
                float vert = smoothstep(0.0, 0.12, uv.y) * (1.0 - smoothstep(0.45, 1.0, uv.y));
                float d = saturate(n) * side * side * vert;
                float near = saturate(distance(_WorldSpaceCameraPos, i.wpos) / max(_NearFade, 0.001) - 0.5);
                fixed4 c = fixed4(_Color.rgb * (CSR_RoomLightColor() * 0.6 + 0.4), saturate(d * _Color.a * 2.2) * near);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback Off
}
