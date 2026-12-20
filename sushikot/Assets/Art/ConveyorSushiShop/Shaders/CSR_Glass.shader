// Conveyor Sushi Restaurant - shop glass (windows, display cases, plate covers, acrylic screens).
// Unlit transparent: tinted body, Fresnel edge, a reflection of a fake shop ceiling (rows of light panels),
// a sharp highlight and faint smudges (fingerprints / wiping marks) that only show at grazing angles.
Shader "Conveyor Sushi/Glass"
{
    Properties
    {
        _Color ("Tint (alpha = opacity facing you)", Color) = (0.85, 0.92, 0.95, 0.08)
        _EdgeColor ("Edge Colour", Color) = (0.55, 0.75, 0.72, 1)
        _FresnelPower ("Fresnel Power", Range(1, 8)) = 4
        _Reflection ("Reflection", Range(0, 2)) = 0.8
        _LightGrid ("Ceiling Light Grid (per metre)", Range(0.1, 2)) = 0.45
        _Highlight ("Highlight", Range(0, 4)) = 1.2
        _Smudge ("Smudges", Range(0, 1)) = 0.35
        _SmudgeScale ("Smudge Scale", Range(1, 40)) = 9
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        CGINCLUDE
        #include "CSR_Common.cginc"

        fixed4 _Color, _EdgeColor;
        float _FresnelPower, _Reflection, _LightGrid, _Highlight, _Smudge, _SmudgeScale;

        struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct v2f
        {
            float4 pos : SV_POSITION;
            float3 wpos : TEXCOORD0;
            float3 wnrm : TEXCOORD1;
            UNITY_FOG_COORDS(2)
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
            UNITY_TRANSFER_FOG(o, o.pos);
            return o;
        }

        fixed4 frag(v2f i, fixed facing : VFACE) : SV_Target
        {
            float3 n = normalize(i.wnrm) * (facing > 0 ? 1.0 : -1.0);
            float3 v = normalize(_WorldSpaceCameraPos - i.wpos);
            float ndv = saturate(dot(n, v));
            float fres = 0.04 + 0.96 * pow(1.0 - ndv, _FresnelPower);
            float3 r = reflect(-v, n);
            float3 env = CSR_RoomReflection(r, _LightGrid) * _Reflection;
            // highlight from the light panels straight above
            float hl = pow(saturate(r.y), 64.0) * _Highlight;
            // smudges: soft blotches in world space (windows line up across modules; small covers are too small to notice)
            float2 sp = float2(dot(i.wpos, float3(1.0, 0.0, 0.7)), i.wpos.y + dot(i.wpos, float3(0.0, 0.0, 0.3))) * _SmudgeScale;
            float sm = smoothstep(0.55, 0.85, CSR_Fbm(sp)) * _Smudge;
            float graze = 1.0 - ndv;
            float3 col = _Color.rgb * 0.25 + env * fres + _EdgeColor.rgb * pow(graze, 6.0) * 0.25 + CSR_RoomLightColor() * hl;
            col += sm * (0.2 + graze) * 0.35;
            float a = saturate(_Color.a + fres * 0.85 + hl * 0.5 + sm * (0.04 + graze * 0.2) + pow(graze, 6.0) * 0.3);
            fixed4 c = fixed4(col, a);
            UNITY_APPLY_FOG(i.fogCoord, c);
            return c;
        }
        ENDCG

        // back faces first, then front faces: the blend order is the same every frame
        Pass
        {
            Cull Front
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            ENDCG
        }
        Pass
        {
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            ENDCG
        }
    }
    Fallback Off
}
