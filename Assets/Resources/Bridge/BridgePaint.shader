Shader "Dynasty of Heroes/Bridge Paint" {
    Properties { _MainTex ("Paint", 2D) = "white" {} }
    SubShader {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        ZWrite On
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Vertex { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            sampler2D _MainTex;
            Varyings vert(Vertex v) {
                Varyings o;
                o.position=UnityObjectToClipPos(v.position);
                o.uv=v.uv;
                return o;
            }
            fixed4 frag(Varyings v) : SV_Target {
                fixed4 paint=tex2D(_MainTex,v.uv);
                clip(paint.a-0.4);
                return paint;
            }
            ENDCG
        }
    }
}
