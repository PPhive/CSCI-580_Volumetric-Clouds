Shader "Custom/LowPolyPhong"
{
    // Uniforms
    Properties
    {
        // Ambient
        _ColorAmbient ("ColorAmbient", Color) = (1,1,1,1)
        _AmbientIntensity ("AmbientIntensity", Float) = 1.0
        _AmbientColor ("AmbientColor", Color) = (1,1,1,1)

        // Diffuse
        _ColorDiffuse ("ColorDiffuse", Color) = (1,1,1,1)

        // Specular
        _ColorSpecular ("ColorSpecular", Color) = (1,1,1,1)
        _SpecularPower ("SpecularPower", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // Uniform declarations
            // CBUFFER_START and CBUFFER_END is required to make Unity shader SRP Batcher compatible
            CBUFFER_START(UnityPerMaterial)
                float4 _ColorAmbient;
                float _AmbientIntensity;
                float4 _AmbientColor;

                // Diffuse
                float4 _ColorDiffuse;

                // Specular
                float4 _ColorSpecular;
                float _SpecularPower;
            CBUFFER_END

            // Struct that is passed into vertex shader
            struct Attributes {
                float4 objectSpacePos: POSITION;
                float3 objectSpaceNormal: NORMAL;

                float2 uv: TEXCOORD0;
            };

            // Struct that is passed out of the vertex shader and into fragment shader
            struct Varyings {
                float3 worldSpacePos: TEXCOORD2;
                float3 worldSpaceNormal: TEXCOORD1;

                float4 clipSpacePos: SV_POSITION;
            };

            // Vertex Shader
            // Needs to return the position and normal for phong shading
            Varyings vert(Attributes IN) {
                Varyings OUT;

                OUT.clipSpacePos = TransformObjectToHClip(IN.objectSpacePos.xyz);

                // Converts the position of a vertex in object space to positions in world space, view space, clip space, and normalized device coordinates.
                // Converts object space pos to world space, view space, clip space, and normalized device coords
                VertexPositionInputs positions = GetVertexPositionInputs(IN.objectSpacePos);

                // Only need world space
                OUT.worldSpacePos = positions.positionWS.xyz;

                // Converts object space normal to tangent, bitangent, and world space normal

                // Cover edges - LERP Normals
                // Lerp(normal from current sphere's center, normal from cloud's center (origin))
                float3 normalFromSphereCenter = normalize(IN.objectSpaceNormal.xyz);
                float3 normalFromCloudCenter = normalize(IN.objectSpacePos.xyz);
                float3 objectSpaceLerpedNormal = lerp(normalFromSphereCenter, normalFromCloudCenter, 0.80);

                VertexNormalInputs normals = GetVertexNormalInputs(objectSpaceLerpedNormal);

                // Only need world space normal
                OUT.worldSpaceNormal = normals.normalWS;

                return OUT;
            }

            // Fragment shader, returns a color
            float4 frag(Varyings IN) : SV_Target {
                float4 color = 0;
                float3 diffuse = 0;
                float3 specular = 0;

                // Ambient
                float3 ambient = _ColorAmbient * _AmbientIntensity * _AmbientColor;

                // Assuming sunlight is the only correct source
                Light sunlight = GetMainLight();
                float3 lightVector = sunlight.direction;

                // Diffuse
                float diffuseIntensity = dot(normalize(IN.worldSpaceNormal), normalize(lightVector));
                if (diffuseIntensity > 0){
                    diffuse += _ColorDiffuse * diffuseIntensity * sunlight.color;

                    // Specualar
                    float3 viewVector = GetCameraPositionWS() - IN.worldSpacePos;
                    float3 reflection = 2.0 * dot(normalize(lightVector), normalize(IN.worldSpaceNormal)) * normalize(IN.worldSpaceNormal) - normalize(lightVector);
                    float reflectDotView = dot(normalize(reflection), normalize(viewVector));

                    if (reflectDotView > 0){
                        float intensity = pow(reflectDotView, _SpecularPower);
                        specular += _ColorSpecular * intensity * sunlight.color;
                    }
                }

                color = float4(ambient + diffuse + specular, 1);
                return color;
            }

            ENDHLSL
        }
    }
}
