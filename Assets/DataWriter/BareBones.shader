Shader "Custom/BareBones"
{
    Properties
    {
        _Color1("Color 1", Color) = (1,0,0,1)
        _Color2("Color 2", Color) = (0,1,0,1)
        
        _CenterX("Center X", Range(0,1)) = .5
        _CenterY("Center Y", Range(0,1)) = .5
        
        _Smooth1("Smooth 1", Range(0,1)) = 0
        _Smooth2("Smooth 2", Range(0,1)) = 1
        
        //_RecordTime("Record Time", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags {
            "RenderType"="Opaque"
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            // VivifyTemplate Libraries
            // #include "Assets/VivifyTemplate/Utilities/Shader Functions/Noise.cginc"
            // #include "Assets/VivifyTemplate/Utilities/Shader Functions/Colors.cginc"
            // #include "Assets/VivifyTemplate/Utilities/Shader Functions/Math.cginc"
            // #include "Assets/VivifyTemplate/Utilities/Shader Functions/Easings.cginc"
        
            half4 _Color1;
            half4 _Color2;
            float _CenterX;
            float _CenterY;
            float _Smooth1;
            float _Smooth2;
            
            float _RecordTime; // Global record time
            float _RecordDeltaTime; // Global record delta time
            float _RecordLength; // Global record length
            float _RecordFPS; // Global record length

            struct appdata
            {
                float4 vertex : POSITION;
                float4 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // Based on https://stackoverflow.com/questions/20813312/anglegradient-in-wpf/21096028#21096028
            float4 getAngleGradient(float2 uv, float2 center, float4 color1, float4 color2)
            {
                float2 p = center-uv;
                float angle = (atan2(p.x, p.y) + UNITY_PI) / UNITY_TWO_PI;
                float4 f = lerp(color1, color2, angle);
                return f;
            }

            // Based on https://stackoverflow.com/questions/20813312/anglegradient-in-wpf/21096028#21096028
            float getAngleGradient(float2 uv, float2 center)
            {
                float2 p = center-uv;
                float angle = (atan2(p.x, p.y) + UNITY_PI) / UNITY_TWO_PI;
                return angle;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                float2 center = float2(_CenterX, _CenterY);
                float gradient = getAngleGradient(i.uv, center);
                //return getAngleGradient(i.uv, center, _Color1, _Color2);
                
                //gradient += _Time.y;
                //gradient += _RecordTime.x*.5;
                gradient += _RecordTime.x;
                gradient = frac(gradient);
                
                float gradient2 = gradient;
                gradient = smoothstep(_Smooth1, _Smooth2, gradient);
                gradient2 = smoothstep(_Smooth1, _Smooth2, 1-gradient2);
                
                return gradient + gradient2;
                
                return 1;
            }
            ENDCG
        }
    }
}
