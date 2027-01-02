// Soft halo around a ball, drawn on a quad that always faces the camera.
// Lives in Resources so that builds include it.
Shader "Billiards/Ball Glow"
{
    Properties
    {
        _Color ("Colour", Color) = (0, 0.7, 1, 1)
        _Inner ("Ball edge, as a fraction of the halo", Range(0.1, 0.9)) = 0.42
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float  _Inner;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                const float lift = 0.8;    // Brought towards the camera so the felt doesn't bury it.

                float3 centre = UnityObjectToViewPos(float3(0, 0, 0));
                float  size   = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20));
                float  shrink = 1;

                if (unity_OrthoParams.w > 0.5)
                {
                    centre.z += lift;
                }
                else
                {
                    // Sliding along the view ray keeps the same size and position on screen.
                    shrink  = max(0.1, (-centre.z - lift) / -centre.z);
                    centre *= shrink;
                }

                centre.xy += v.vertex.xy * size * shrink;

                v2f o;
                o.pos = mul(UNITY_MATRIX_P, float4(centre, 1));
                o.uv  = v.vertex.xy * 2;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float r     = length(i.uv);
                float fade  = saturate(1 - (r - _Inner) / (1 - _Inner));
                float alpha = smoothstep(_Inner - 0.08, _Inner + 0.02, r) * fade * fade;
                float pulse = 0.8 + 0.2 * sin(_Time.y * 5);

                return fixed4(_Color.rgb * 1.8, alpha * pulse * _Color.a);
            }
            ENDCG
        }
    }
}
