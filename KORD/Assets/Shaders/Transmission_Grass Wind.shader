// Grass blades with wind sway, distance fade-out and one-pass lighting, rebuilt from the shipped programs.
// The grass field sets _GrassFade (fade start/end distance) and _ProbeLight (baked light: rgb ambient, a = main light
// weight) per blade. Blades shrink towards their pivot as they near a per-blade random fade distance, bend above
// _RootHeight (full bend at _BladeHeight), and are lit with |N.L| so both faces get light. Alpha-to-coverage cutout
// with a screen-space sharpened edge.
// The shipped build also declared fog and Bakery volume keywords (BAKERY_VOLUME, BAKERY_VOLROTATION), but shipped no
// variant using them, so their code is not recoverable and is not reproduced here.
Shader "Transmission/Grass Wind"
{
    Properties
    {
        _MainTex ("Grass RGBA", 2D) = "white" {}
        _Color ("Tint", Color) = (0.65, 0.8, 0.5, 1)
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.45
        _WindStrength ("wind (metres)", Range(0, 2)) = 0.15
        _WindSpeed ("Wind speed", Range(0, 10)) = 2
        _WindScale ("gust freq", Range(0.01, 5)) = 0.6
        _WindDirection ("Wind direction XZ", Vector) = (1, 0, 0.3, 0)
        _RootHeight ("bend start height (m)", Float) = 0
        _BladeHeight ("bend full height (m)", Float) = 1
        [HideInInspector] _GrassFade ("fade start/end (grass field set it)", Vector) = (10000, 10001, 0, 0)
        [HideInInspector] _ProbeLight ("baked light (grass field set it)", Color) = (1, 1, 1, 1)
        [Header(Bakery)] [Toggle(BAKERY_VOLUME)] _BakeryVolume ("Bakery volume", Float) = 0
        [Toggle(BAKERY_VOLROTATION)] _BakeryVolRotation ("Volume supports rotation", Float) = 0
        [Toggle] _BakeryVolumeMask ("main light shadow from volume mask", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" "DisableBatching" = "True" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off
            AlphaToMask On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Cutoff;
            float _WindStrength;
            float _WindSpeed;
            float _WindScale;
            float4 _WindDirection;
            float _RootHeight;
            float _BladeHeight;
            float4 _GrassFade;
            fixed4 _LightColor0;

            UNITY_INSTANCING_BUFFER_START(GrassProps)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _ProbeLight)
            UNITY_INSTANCING_BUFFER_END(GrassProps)

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed3 light : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                float3 pivot = unity_ObjectToWorld._m03_m13_m23;

                // Per-blade random fade distance between 30% into the fade band and its end.
                float rnd = frac(sin(dot(pivot.xz, float2(12.9898, 78.233))) * 43758.5453);
                float band = _GrassFade.y - _GrassFade.x;
                float fadeStart = band * 0.3 + _GrassFade.x;
                float fadeWidth = max(band * 0.3, 0.001);
                float fadeAt = rnd * (_GrassFade.y - fadeStart) + fadeStart;
                float scale = saturate((fadeAt - distance(pivot, _WorldSpaceCameraPos)) / fadeWidth);

                float3 offset = mul(unity_ObjectToWorld, v.vertex).xyz - pivot;
                float3 worldPos = offset * scale + pivot;

                float bend = saturate((offset.y * scale - _RootHeight) / max(_BladeHeight, 0.001));
                bend *= bend;

                float t = _Time.y * _WindSpeed;
                float ripple = sin(t * 2.7 + (worldPos.x + worldPos.x) + worldPos.z * 3.0);
                float gust = sin(dot(pivot.xz, float2(0.73, 1.17)) * _WindScale + t);
                float2 dir = _WindDirection.xz / max(length(_WindDirection.xz), 0.001);
                worldPos.xz += bend * ((ripple * 0.2 + gust) * dir * _WindStrength);

                o.pos = mul(UNITY_MATRIX_VP, float4(worldPos, 1.0));
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);

                float3 normal = UnityObjectToWorldNormal(v.normal);
                float3 toLight = _WorldSpaceLightPos0.xyz - worldPos * _WorldSpaceLightPos0.w;
                float lenSq = dot(toLight, toLight);
                float ndl = lenSq > 1e-8 ? abs(dot(normal, toLight)) * rsqrt(lenSq) : 0.0;
                fixed4 probe = UNITY_ACCESS_INSTANCED_PROP(GrassProps, _ProbeLight);
                o.light = _LightColor0.rgb * probe.a * ndl + max(probe.rgb, 0.0);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                float4 col = tex * _Color;
                fixed alpha = (tex.a * _Color.a - _Cutoff) / max(fwidth(col.a), 0.0001) + 0.5;
                clip(alpha);
                return fixed4(col.rgb * i.light, alpha);
            }
            ENDCG
        }
    }
}
