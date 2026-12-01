Shader "HAM Particles/CRT 2D/Texture Sampling"
{
    Properties
    {
        [NoScaleOffset] _UV1Tex("HAM Particles UV1", 2D) = "white" {}
        //[Toggle(SHOW_UV1)]
        _ShowUV1("Show HAM Particles UV1", Range(0,1)) = 0
        [NoScaleOffset] _ColorTex("HAM Particles Color", 2D) = "white" {}
        [NoScaleOffset] _DepthTex("HAM Particles Depth", 2D) = "white" {}
        [NoScaleOffset] _XYZBiasTex("HAM Particles XYZ Bias", 2D) = "white" {}
        _Offset("Offset", Range(0,1)) = 0
        _UVMode("UV Mode (View 1, Drones)", Range(0,1)) = 0
    }
    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "PreviewType" = "Skybox"
        }

        Blend One Zero
        Lighting Off
        ZTest Always
        ZWrite Off

        Pass
        {
            Name "CRT Texture Sampler"
            CGPROGRAM
            #pragma vertex crt_vert
            #pragma fragment frag
            #include "Assets/_OwenTheProgrammer/ShaderGrimoire/CRT2D/Shaders/CRTStandard2D.cginc"

            float _ShowUV1;
            float _Offset;
            sampler2D _UV1Tex;
            sampler2D _ColorTex;
            sampler2D _DepthTex;
            sampler2D _XYZBiasTex;
            
            #define OUTPUT_W 1920.0
            #define OUTPUT_H 1080.0
            
            int is_valid_bounds(float2 target, float2 min, float2 max)
            {
                // todo: reimplement this without if/else for performance reasons
                // upper
                if (target.x > max.x) return 0;
                if (target.y > max.y) return 0;
                
                // lower
                if (target.x < min.x) return 0;
                if (target.y < min.y) return 0;
                
                // pass
                return 1;
            }
            inline int is_valid_bounds(float2 target)
            {
                return is_valid_bounds(target, 0, 1);
            }
            
            // https://stackoverflow.com/questions/3451553/value-remapping
            inline float map(float value, float low1, float high1, float low2, float high2)
            {
                return low2 + (value - low1) * (high2 - low2) / (high1 - low1);
            }
            
            float2 map(float2 value, float2 low1, float2 high1, float2 low2, float2 high2)
            {
                return float2(
                    map(value.x, low1.x, high1.x, low2.x, high2.x),
                    map(value.y, low1.y, high1.y, low2.y, high2.y));
            }
            
            float4 lasers(crt_v2f i)
            {
                /* Laser video map experiments.
                // Laser 1: 552, 304 // 208 x 208 (Spotlight Gobo Space)
                // Laser 2: 1312, 208 // 304 x 304 (Cloud Depth)
                // Laser 3: 1616, 208 // 304 x 304 (Cloud Color)
                // 
                // Laser 4: 760, 208 // 552 x 38 (304/8=38, DJ Logo Space)
                // Laser 5: 760, 246 // 552 x 38 (304/8=38, DJ Logo Space)
                // Laser 6: 760, 284 // 552 x 38 (304/8=38, DJ Logo Space)
                // Laser 7: 760, 208 // 552 x 38 (304/8=38, DJ Logo Space)
                // Laser 8: 760, 208 // 552 x 38 (304/8=38, DJ Logo Space)
                // Laser 9: 760, 208 // 552 x 38 (304/8=38, DJ Logo Space)
                // Laser 10: 760, 208 // 552 x 38 (304/8=38, DJ Logo Space)
                // Laser 11: 760, 208 // 552 x 38 (304/8=38, DJ Logo Space)
                // 
                // Laser 12: 760, 208 // 552 x 304 (DJ Logo Space)
                */
                // Y is flipped for CRTs!
                
                // Laser 12 uv size, pixel size
                float4 laser12_offset = float4(760.0/OUTPUT_W, 208.0/OUTPUT_H, 760, 208);
                //float4 laser12_offset = float4(760.0/OUTPUT_W, 568.0/OUTPUT_H, 760, 208);
                float4 laser12_size = float4(552.0/OUTPUT_W, 304.0/OUTPUT_H, 552, 304);
                //laser12_offset.x = 1-laser12_offset.x;
                //laser12_offset.y = 1-laser12_offset.y;
                //laser12_offset.y = laser12_size.y + ;
                //laser12_offset -= float4(0,0,1920,1080);
                
                float2 offset = float2(760.0/1920.0, 208.0/1080.0);
                float2 size = float2(552.0/1920.0, 304.0);
                
                // convert crt coords to laser coords (scale)
                float2 laser12_uv = frac(i.crt_uv.xy/laser12_size.xy + offset); // pixel 
                //laser12_uv = clamp(laser12_uv,(float2)0,(float2)1);
                //float2 laser12_uv = frac(i.crt_uv.xy); // pixel 
                int valid = is_valid_bounds(laser12_uv,float2(0,0),float2(1,1));
                return float4(laser12_uv,0,1)*valid;
                
                /*//if (i.crt_uv.x > 1 || i.crt_uv.y > 1) return 0; // xy is 0 to 1!
                //return float4(laser12_uv,0,1);
                //return float4(i.crt_uv.xy,0,1);
                
                // Map crt UV to choosen video map space
                //return float4(i.crt_uv.xy,0,1);
                //float2 dj_logo_uv = map(i.crt_uv.xy, float2(0,0), float2(1,1), float2(0,0), laser12_size.xy);
                
                // so we do stuff on main uv, then map it to laser space
                // 1) do stuff
                // use clamp for stretching edges (tho why?)
                float2 s = frac(i.crt_uv.xy+laser12_offset.xy);
                return float4(s,0,1);
                // put it 
                // 1) offset
                
                return float4(frac(_Time.x),0,0,1);
                
                //float2 dj_logo_uv = map(i.crt_uv.xy, float2(0,0), float2(1,1), float2(0,0), laser12_size.xy);
                float2 dj_logo_uv = i.crt_uv.xy + laser12_offset.xy;
                //float2 dj_logo_uv = i.crt_uv.xy/2;
                return float4(dj_logo_uv,0,1);
                
                // if uv is between specific coords -> draw texel,
                //float2 output_uv = (float2)0 + laser12_uv; // no offset, starts right at 0
                float4 output = 1;
                
                int valid = is_valid_bounds(
                    dj_logo_uv, 
                    laser12_offset.xy, 
                    laser12_offset.xy+laser12_size.xy);
                
                int valid2 = is_valid_bounds(
                    i.crt_uv, 
                    laser12_offset.xy, 
                    laser12_offset.xy+laser12_size.xy);
                
                output = sin(dj_logo_uv.x);
                
                //output = is_valid_bounds(i.crt_uv.xy) ? output : (float4)0;
                
                return output;*/
            }
            
            float4 ham_particles(crt_v2f i)
            {
                // HAM Particles
                // Size of texture. x: 0.2958, y: 0.526 (input/output), pixel input zw
                float4 ham_size = float4(568/OUTPUT_W, 568/OUTPUT_H, 568, 568);
                
                // convert CRT coords to ham-sized coords // ex.: 0.25 / .2958
                float2 ham_uv = i.crt_uv.xy / ham_size.xy;
                
                // single texel
                float2 texelSize = (float2)1/ham_size.zw;
                float2 texelOffset = float2(texelSize.x,0);
                //texelOffset *= 2; // increase offset of each segment by two texels
                texelOffset *= 0; // clear offset
                
                // Color
                float2 color_uv = (float2)0 + ham_uv; // no offset, starts right at 0
                float4 color = tex2D(_ColorTex, color_uv);
                
                // Depth
                float2 depth_uv = float2(-1,0) + ham_uv - texelOffset; // offset
                float4 depth = tex2D(_DepthTex, depth_uv);
                
                // Bias
                float2 bias_uv = float2(-2,0) + ham_uv - texelOffset*2; // double offset
                float4 bias = tex2D(_XYZBiasTex, bias_uv);
                
                // clear color if it's behind the bounds
                color = is_valid_bounds(color_uv) ? color : (float4)0;
                //return color;
                depth = is_valid_bounds(depth_uv) ? depth : (float4)0;
                //return depth;
                bias = is_valid_bounds(bias_uv) ? bias : (float4)0;
                //return bias;
                return color + depth + bias;
            }
            

            float4 frag(crt_v2f i) : SV_Target
            {
                //float4 outColor = saturate(lasers(i) + ham_particles(i));
                //float4 outColor = lasers(i);
                float4 outColor = ham_particles(i);
                
                float4 preview_uv1 = tex2D(_UV1Tex, i.crt_uv.xy);
                outColor = (outColor * (1-_ShowUV1)) + (preview_uv1 * _ShowUV1);
                
                return outColor;
            }

            ENDCG
        }
    }
}
