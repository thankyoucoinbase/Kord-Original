// Full-screen colour grade (ColorGrade component), rebuilt from the shipped programs: exposure in stops, tint,
// shadow/highlight split toning by luminance, saturation, and contrast as a power curve around 18% grey.
Shader "Hidden/Gorilla/Color Grade"
{
    Properties
    {
        _MainTex ("", 2D) = "white" {}
    }
    SubShader
    {
        Pass
        {
            Cull Off
            ZWrite Off
            ZTest Always

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            UNITY_DECLARE_SCREENSPACE_TEXTURE(_MainTex);
            float _Exposure;
            float _Contrast;
            float _Saturation;
            float3 _Tint;
            float3 _Shadows;
            float3 _Highlights;

            static const float3 kLuma = float3(0.2126, 0.7152, 0.0722);
            static const float kMidGrey = 0.18;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 src = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_MainTex, i.uv);
                float3 col = src.rgb * exp2(_Exposure) * _Tint;
                float3 split = lerp(_Shadows, _Highlights, saturate(dot(col, kLuma)));
                col *= split;
                float luma = dot(col, kLuma);
                col = lerp(luma.xxx, col, _Saturation);
                col = pow(max(col, 1e-5) / kMidGrey, _Contrast) * kMidGrey;
                return half4(col, src.a);
            }
            ENDCG
        }
    }
}
