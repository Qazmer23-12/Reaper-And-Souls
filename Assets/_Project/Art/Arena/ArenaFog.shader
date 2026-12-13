// Unlit drifting fog for the arena (URP 2D Renderer).
// The texture is laid out in world space, scrolls in whole-pixel steps and is masked by the arena rect:
// full fog in the abyss, a light band on the outer plates, a clear center.
Shader "ReaperAndSouls/ArenaFog"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Fog Texture", 2D) = "white" {}
        _PixelsPerUnit ("Pixels Per Unit", Float) = 16
        _Drift ("Drift (units/s)", Vector) = (0.1, 0.03, 0, 0)
        _Offset ("Offset (units)", Vector) = (0, 0, 0, 0)
        _Scale ("Texture Scale", Float) = 1
        _Opacity ("Opacity", Range(0, 1)) = 1
        _ArenaRect ("Arena Rect (center xy, half size zw)", Vector) = (0, 0, 20, 12)
        _BandWidth ("Band Width On Plates (units)", Float) = 2
        _BandOpacity ("Band Opacity At Border", Range(0, 1)) = 0.5
        _AbyssOpacity ("Abyss Opacity", Range(0, 1)) = 1
        _AbyssFade ("Abyss Fade-In Distance (units)", Float) = 1.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_TexelSize;
                float _PixelsPerUnit;
                float4 _Drift;
                float4 _Offset;
                float _Scale;
                float _Opacity;
                float4 _ArenaRect;
                float _BandWidth;
                float _BandOpacity;
                float _AbyssOpacity;
                float _AbyssFade;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.positionWS = positionWS.xy;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float ppu = max(_PixelsPerUnit, 1);
                // Work on world pixel centres and move in whole pixels, so the pixel art never smears.
                float2 p = (floor(input.positionWS * ppu) + 0.5) / ppu;
                float2 drift = floor(_Time.y * _Drift.xy * ppu) / ppu;
                float2 textureSize = _MainTex_TexelSize.zw / ppu * _Scale;
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, (p - drift + _Offset.xy) / textureSize);

                // Distance into the arena from its border: > 0 on the plates, < 0 in the abyss.
                float2 toBorder = _ArenaRect.zw - abs(p - _ArenaRect.xy);
                float inside = min(toBorder.x, toBorder.y);
                float mask = inside > 0
                    ? _BandOpacity * (1 - saturate(inside / max(_BandWidth, 0.001)))
                    : lerp(_BandOpacity, _AbyssOpacity, saturate(-inside / max(_AbyssFade, 0.001)));

                color.a *= mask * _Opacity;
                return color;
            }
            ENDHLSL
        }
    }
}
