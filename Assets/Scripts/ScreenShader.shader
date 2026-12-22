Shader "Custom/ScreenShader"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 texel = _BlitTexture_TexelSize.xy;
                float2 uv = input.texcoord;
                float difference = 0.0f;
                
                half4 original = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        half4 sample = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(x, y));
                        difference += abs(original.r - sample.r);
                        difference += abs(original.g - sample.g);
                        difference += abs(original.b - sample.b);
                    }
                }
                difference /= 9;
                
                if (difference > 0.02f)
                    return half4(original.r * 0.2f, original.g * 0.2f, original.b * 0.2f, 1.0f);
                
                return original;
            }
            ENDHLSL
        }
    }
}
