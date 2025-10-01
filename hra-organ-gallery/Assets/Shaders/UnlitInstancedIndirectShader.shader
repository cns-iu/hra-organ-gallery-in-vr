Shader "Custom/UnlitInstancedIndirect"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct InstanceData
            {
                float3 position;
                float3 scale;
                float4 color;
            };

            StructuredBuffer<InstanceData> _PerInstanceData;
            float4x4 _RootMatrix;

            struct appdata
            {
                float3 vertex : POSITION;
                uint instanceID : SV_InstanceID;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                InstanceData data = _PerInstanceData[v.instanceID];
                float3 scaled = v.vertex * data.scale;
                float4 worldPos = mul(_RootMatrix, float4(data.position + scaled, 1));
                o.pos = UnityObjectToClipPos(worldPos.xyz);
                o.color = data.color;
                return o;
            }

            sampler2D _MainTex;
            float4 frag(v2f i) : SV_Target
            {
                return i.color;
            }
            ENDCG
        }
    }
}
