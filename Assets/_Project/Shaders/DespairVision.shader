// Draws darkness over the whole screen except for a soft circle around the player.
// It sits on one big quad in front of the world; every pixel only asks "how far am I from the player?".
Shader "Hopeless/DespairVision"
{
    Properties
    {
        _Color ("Darkness colour", Color) = (0.01, 0.008, 0.025, 1)
        _Center ("Player position (world xy)", Vector) = (0, 0, 0, 0)
        _Radius ("Visible radius (world units)", Float) = 6
        _Softness ("Edge softness (0..1 of the radius)", Range(0.05, 1)) = 0.5
        _Darkness ("Darkness outside the circle", Range(0, 1)) = 0.9
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Center;
                float _Radius;
                float _Softness;
                float _Darkness;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 world : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS);
                o.positionCS = TransformWorldToHClip(world);
                o.world = world.xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float distanceToPlayer = distance(i.world, _Center.xy);
                // 0 inside the circle, 1 outside, with a soft edge in between.
                float outside = smoothstep(_Radius * (1 - _Softness), _Radius, distanceToPlayer);
                return half4(_Color.rgb, outside * _Darkness);
            }
            ENDHLSL
        }
    }
}
