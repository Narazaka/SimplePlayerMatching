Shader "SimpleVRBillboard/Cutout"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color Tint", Color) = (1,1,1,1)
        _Cutout ("Cutout Threshold", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Cutout" "Queue"="AlphaTest" "VRCFallback"="Cutout" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma fragment frag

            #include "UnityCG.cginc"
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _Cutout;

            #include "./VRBillboard.cginc"

            fixed4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                fixed4 color = tex2D(_MainTex, i.uv) * _Color;
                clip(color.a - _Cutout);
                UNITY_APPLY_FOG(i.fogCoord, color);
                return color;
            }
            ENDCG
        }
    }
}
