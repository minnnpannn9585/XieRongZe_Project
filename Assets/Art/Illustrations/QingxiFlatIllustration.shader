Shader "Clearbrook/Flat Illustration"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [MainColor] _Color ("Tint", Color) = (1, 1, 1, 1)
        _Flatness ("Flatness", Range(0, 1)) = 0
        _PaletteSmoothness ("Palette Smoothness (Texels)", Range(0, 3)) = 2
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _AlphaTex ("External Alpha", 2D) = "white" {}
        [HideInInspector] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "CanUseSpriteAtlas" = "True"
            "PreviewType" = "Plane"
        }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        // Use the 2D renderer's unlit sprite pass.
        Pass
        {
            Name "FlatIllustrationUnlit"
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex FlatIllustrationVertex
            #pragma fragment FlatIllustrationFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ SKINNED_SPRITE
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_AlphaTex);
            SAMPLER(sampler_AlphaTex);
            float4 _MainTex_TexelSize;

            // Keep the layout identical for all variants so SRP batching stays available.
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Flatness;
                half _PaletteSmoothness;
                half _EnableExternalAlpha;
            CBUFFER_END

            #include "QingxiIllustrationPalette.hlsl"

            half4 SampleIllustration(float2 uv)
            {
                half4 sampled = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                #if defined(ETC1_EXTERNAL_ALPHA)
                    half externalAlpha = SAMPLE_TEXTURE2D(_AlphaTex, sampler_AlphaTex, uv).r;
                    sampled.a = lerp(sampled.a, externalAlpha, _EnableExternalAlpha);
                #endif
                return sampled;
            }

            float3 SmoothPaletteSource(float2 uv, half4 center)
            {
                if (_PaletteSmoothness <= 0.001) return center.rgb;

                float2 stepUV = abs(_MainTex_TexelSize.xy) * _PaletteSmoothness;
                float3 totalColor = 0;
                float totalWeight = 0;
                [unroll]
                for (int y = -1; y <= 1; ++y)
                {
                    [unroll]
                    for (int x = -1; x <= 1; ++x)
                    {
                        half4 neighbor = (x == 0 && y == 0)
                            ? center : SampleIllustration(uv + float2(x, y) * stepUV);
                        float spatialWeight = (x == 0 ? 2.0 : 1.0) * (y == 0 ? 2.0 : 1.0);
                        // Ignore hidden RGB and strongly downweight nearly transparent fringes.
                        float alphaWeight = neighbor.a * neighbor.a;
                        // Keep distinct edges such as windows and roofs from bleeding together.
                        float3 difference = neighbor.rgb - center.rgb;
                        float edgeWeight = saturate(1.0 - dot(difference, difference) * 16.0);
                        float weight = spatialWeight * alphaWeight * edgeWeight * edgeWeight;
                        totalColor += neighbor.rgb * weight;
                        totalWeight += weight;
                    }
                }
                return totalWeight > 0.00001 ? totalColor / totalWeight : center.rgb;
            }

            Varyings FlatIllustrationVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                // Use URP's sprite instance tint exactly once, as its built-in shader does.
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }

            half4 FlatIllustrationFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                // Sprite UVs already include the atlas rect; do not apply a material ST.
                half4 source = SampleIllustration(input.uv);
                // Flatness zero is an exact original-texture path, with no filter work.
                if (_Flatness <= 0.0 || source.a <= 0.0) return source * input.color;

                // sRGB texture sampling is decoded by the GPU in Linear projects.
                // Compare in the palette's sRGB space, then return to the render space.
                // Only palette selection is smoothed. Silhouettes retain their original alpha.
                float3 srgb = SmoothPaletteSource(input.uv, source);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    srgb = LinearToSRGB(srgb);
                #endif
                float3 flatColor = NearestPaletteColor(srgb);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    flatColor = SRGBToLinear(flatColor);
                #endif

                source.rgb = lerp(source.rgb, flatColor, saturate(_Flatness));
                // Apply tints after mapping: fades remain smooth and source alpha is untouched.
                return source * input.color;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
