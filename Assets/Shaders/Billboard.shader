// This shader draws a texture on the mesh.
// AI assistances (OpenAI ChatGPT, 2026):
// -Assisted with world-space noise scaling, size-dependent opacity.
// -Assisted with debugging.


Shader "Assets/Shader/Billboard.shader"
{
    // The _BaseMap variable is visible in the Material's Inspector, as a field
    // called Base Map.
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _WorleyMap("Worley Map", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                // The uv variable contains the UV coordinate on the texture for the
                // given vertex.
                float2 uv           : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS  : SV_POSITION;
                // The uv variable contains the UV coordinate on the texture for the
                // given vertex.
                float2 uv           : TEXCOORD0;

                // 
                float2 noiseUV : TEXCOORD1;
                float2 objScale : TEXCOORD2;
                float2 noiseTransform : TEXCOORD3;
            };

            // This macro declares _BaseMap as a Texture2D object.
            TEXTURE2D(_BaseMap);
            // This macro declares the sampler for the _BaseMap texture.
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_WorleyMap);
            SAMPLER(sampler_WorleyMap);

            CBUFFER_START(UnityPerMaterial)
                // The following line declares the _BaseMap_ST variable, so that you
                // can use the _BaseMap variable in the fragment shader. The _ST
                // suffix is necessary for the tiling and offset function to work.
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                //Al-assisted
                //-------------------------------------------
                // | m00  m01  m02  tx |  Rotation, Scale, Translation
                // | m10  m11  m12  ty |  First 3 columns: transformed local axes
                // | m20  m21  m22  tz |  Column lengths: object scale magnitudes
                // |  0    0    0    1 |  Homogeneous coordinates
                //Lmao we actually learned this in class
                float2 objScale = float2(length(UNITY_MATRIX_M._m00_m10_m20), length(UNITY_MATRIX_M._m01_m11_m21));
                OUT.objScale = objScale;
                OUT.noiseUV = IN.uv * objScale * 0.01;
                //-------------------------------------------

                float4 origin = float4(0, 0, 0, 1);
                float4 world_origin = mul(UNITY_MATRIX_M, origin);
                float4 view_origin = mul(UNITY_MATRIX_V, world_origin);
                float4 world_to_view_translation = view_origin - world_origin;

                float4 world_pos = mul(UNITY_MATRIX_M, IN.positionOS);
                float4 view_pos = world_pos + world_to_view_translation;
                float4 clip_pos = mul(UNITY_MATRIX_P, view_pos);

                // IN.positionOS = clip_pos;

                // OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                // // The TRANSFORM_TEX macro performs the tiling and offset
                // // transformation.
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.positionHCS = clip_pos;
                //Leo: I added this to make each particle have different texture tiling.
                OUT.noiseTransform = world_pos.xy * 0.01;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // The SAMPLE_TEXTURE2D marco samples the texture with the given
                // sampler.
                //Leo: changed uv to noiseUV which is undoes transform scale.
                float Perlin = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.noiseUV * 2 + IN.noiseTransform).a;
                float Perlin2 = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.noiseUV * 5 + IN.noiseTransform / 2).a;
                float Worley = 1 - SAMPLE_TEXTURE2D(_WorleyMap, sampler_WorleyMap, IN.noiseUV * 2 + IN.noiseTransform * 2).a;
                float Worley2 = 1 - SAMPLE_TEXTURE2D(_WorleyMap, sampler_WorleyMap, IN.noiseUV * 6 + IN.noiseTransform * 3).a;
                
                //Create a noise using erosion
                half4 color = half4(1,1,1,1);
                color.a = saturate(1 - Worley + (Perlin * 0.7 - Perlin2 * 0.3));


                float distanceFromCenter = length((IN.uv - float2(0.5, 0.5)) * IN.objScale);
                float radius = IN.objScale.x * 0.5; //Lihang's prefabs were all square quads.

                color.a = saturate(color.a - smoothstep(radius * 0.4, radius, distanceFromCenter) * (Worley2));
                color.a *= 1 - smoothstep(radius * 0.4, radius, distanceFromCenter);
                return color;
            }
            ENDHLSL
        }
    }
}