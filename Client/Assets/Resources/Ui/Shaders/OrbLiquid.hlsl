#ifndef ORB_LIQUID_INCLUDED
#define ORB_LIQUID_INCLUDED

float OrbHash(float2 p)
{
    return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
}

float2 OrbRotate(float2 p, float angle)
{
    float s;
    float c;
    sincos(angle, s, c);
    return float2(c * p.x - s * p.y, s * p.x + c * p.y);
}

float OrbBubble(float2 uv, float time, float index)
{
    float seed = OrbHash(float2(index, 2.3));
    float2 center;
    center.x = 0.18 + 0.64 * OrbHash(float2(index, 8.1));
    center.x += 0.02 * sin(time * 1.35 + index);
    center.y = frac(seed + time * (0.07 + 0.05 * seed));
    float radius = 0.011 + 0.016 * OrbHash(float2(index, 4.4));
    float dist = length(uv - center);
    float ring = saturate(1.0 - abs(dist - radius) * 42.0);
    float core = saturate(1.0 - dist / max(radius, 0.001));
    return ring * 0.55 + core * 0.1;
}

void OrbLiquid_float(float2 UV, float Fill, float Time, UnityTexture2D LiquidTex, out float4 Color)
{
    float2 uv = UV;
    float2 centered = uv - 0.5;
    float radius = length(centered);
    float circle = saturate((0.498 - radius) * 90.0);
    if (circle <= 0.001)
    {
        Color = float4(0, 0, 0, 0);
        return;
    }

    float fill = saturate(Fill);
    // Layout UV y is 0 at the bottom of the well.
    float fromBottom = uv.y;
    float waveGate = saturate(fill * 10.0) * saturate((1.0 - fill) * 10.0 + 0.2);
    float wave = (0.017 * sin(uv.x * 15.0 + Time * 2.35) + 0.009 * sin(uv.x * 28.0 - Time * 3.05 + 1.6)) * waveGate;
    float surface = fill + wave;
    float liquidMask = saturate((surface - fromBottom) * 78.0);

    float2 swirlUv = 0.5 + OrbRotate(centered, Time * 0.16 + 0.28 * sin(Time * 0.65));
    swirlUv += 0.014 * float2(sin(uv.y * 13.0 + Time * 1.55), cos(uv.x * 11.0 - Time * 1.25));
    float4 liquid = SAMPLE_TEXTURE2D(LiquidTex.tex, LiquidTex.samplerstate, saturate(swirlUv));

    float bubbles = 0;
    for (int i = 0; i < 7; i++)
    {
        bubbles += OrbBubble(uv, Time, (float)i);
    }

    float inner = saturate((0.48 - radius) * 6.0);
    float3 emptyCol = float3(0.045, 0.028, 0.034) * (0.55 + 0.45 * inner);
    float3 col = lerp(emptyCol, liquid.rgb, liquidMask);
    col += bubbles * liquidMask * lerp(float3(0.75, 0.88, 1.0), float3(1.0, 0.78, 0.72), liquid.r);

    float meniscus = saturate(1.0 - abs(fromBottom - surface) * 58.0) * saturate(fill * 14.0);
    col += meniscus * float3(1.0, 0.93, 0.86) * 0.42;

    float rim = saturate((radius - 0.37) * 7.5);
    col *= 1.0 - rim * 0.38;
    float spec = saturate(1.0 - length(centered - float2(-0.16, 0.18)) * 7.2);
    col += spec * spec * 0.2 * circle;

    Color = float4(col, circle);
}

void OrbLiquid_half(float2 UV, float Fill, float Time, UnityTexture2D LiquidTex, out half4 Color)
{
    float4 wide;
    OrbLiquid_float(UV, Fill, Time, LiquidTex, wide);
    Color = wide;
}

#endif
