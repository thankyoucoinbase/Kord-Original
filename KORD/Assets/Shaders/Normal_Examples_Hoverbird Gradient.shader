// Normcore's Hoverbird example gradient, rebuilt from the shipped programs: Lambert lighting of the base texture
// tinted by a colour gradient scrolled over time (sampled at u = time * speed, v = 0.5).
Shader "Normal/Examples/Hoverbird Gradient"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        [NoScaleOffset] _ColorTex ("Color Gradient", 2D) = "white" {}
        _ColorSpeed ("Color Speed", Float) = 0.1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }

        CGPROGRAM
        #pragma surface surf Lambert fullforwardshadows addshadow

        sampler2D _MainTex;
        sampler2D _ColorTex;
        float _ColorSpeed;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed3 gradient = tex2D(_ColorTex, float2(_Time.y * _ColorSpeed, 0.5)).rgb;
            o.Albedo = gradient * tex2D(_MainTex, IN.uv_MainTex).rgb;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
