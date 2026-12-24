// The despair wave: a wall of black smoke with a red, burning edge that rolls over the screen.
// One quad in front of the world. Two questions per pixel, both answered with the same noise:
//   1. has the front already passed here? (distance along the direction the wave comes from)
//   2. is this inside the hole around the player? (small in the dark, bigger in lamp light)
Shader "Hopeless/DespairWave"
{
    Properties
    {
        _Color ("Smoke colour", Color) = (0.012, 0.0, 0.02, 1)
        _EdgeColor ("Burning edge", Color) = (0.75, 0.03, 0.08, 1)
        _Center ("Player position (world xy)", Vector) = (0, 0, 0, 0)
        _Source ("Direction the wave comes from (unit vector)", Vector) = (1, 0, 0, 0)
        _Front ("Front: distance from the player along Source", Float) = 15
        _Hole ("Radius that stays clear around the player", Float) = 3
        _Amount ("Overall strength", Range(0, 1)) = 0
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
                float4 _EdgeColor;
                float4 _Center;
                float4 _Source;
                float _Front;
                float _Hole;
                float _Amount;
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

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            // Smooth value noise, 0..1.
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x),
                            lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y);
            }

            // Four layers of it, each finer and weaker: smoke.
            float Smoke(float2 p)
            {
                float sum = 0, weight = 0.5;
                for (int n = 0; n < 4; n++) { sum += Noise(p) * weight; p = p * 2.03 + 17.3; weight *= 0.5; }
                return sum;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = (floor(i.world * 16) + 0.5) / 16 - _Center.xy;   // on the game's own pixel grid
                float2 dir = _Source.xy, side = float2(-dir.y, dir.x);
                float along = dot(p, dir), across = dot(p, side);

                // The smoke streams towards the player; stretched along its way, so it looks like reaching arms.
                float2 flow = float2(along * 0.28 + _Time.y * 1.5, across * 0.75);
                float smoke = Smoke(flow + Smoke(flow * 0.7 - _Time.y * 0.3) * 1.6);

                float front = smoothstep(_Front - 0.9, _Front + 0.9, along + (smoke - 0.5) * 7);
                float ring = smoothstep(_Hole * 0.8, _Hole * 1.3, length(p) + (smoke - 0.5) * 2.6);
                float cover = front * ring;

                float edge = saturate(cover * (1 - cover) * 4);
                float veins = smoothstep(0.56, 0.68, smoke) * cover * 0.35;
                float3 color = _Color.rgb + _EdgeColor.rgb * (edge * 0.8 + veins);
                return half4(color, cover * 0.97 * _Amount);
            }
            ENDHLSL
        }
    }
}
