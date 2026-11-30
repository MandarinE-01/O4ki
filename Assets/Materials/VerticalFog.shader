Shader "Custom/VerticalFog"
{
    Properties
    {
        _Color ("Fog Color", Color) = (0,0,0,1)
    }
    SubShader
    {
        // ”казываем, что объект прозрачный и рендеритс€ после геометрии
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off // ¬идно изнутри и снаружи

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0; // »спользуем UV-координаты дл€ градиента
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            fixed4 _Color;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = _Color;
                
                // i.uv.y идет от 0 (низ) до 1 (верх)
                // «адаем прозрачность: внизу (0) Ч полна€ прозрачность, вверху (1) Ч плотный туман
                col.a = i.uv.y; 

                return col;
            }
            ENDCG
        }
    }
}