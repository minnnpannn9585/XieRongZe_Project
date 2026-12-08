#ifndef QINGXI_ILLUSTRATION_PALETTE_INCLUDED
#define QINGXI_ILLUSTRATION_PALETTE_INCLUDED

// Authored sRGB swatches for world, character, cover and cleanup illustrations.
static const float3 QingxiPalette[34] =
{
    float3(245, 229, 218) / 255.0, // paper
    float3(255, 246, 233) / 255.0, // white
    float3(228, 200, 189) / 255.0, // pink
    float3(228, 163, 154) / 255.0, // blush
    float3(217, 109, 101) / 255.0, // coral
    float3(172, 116, 106) / 255.0, // rust
    float3(151, 125, 115) / 255.0, // bark
    float3(215, 209, 140) / 255.0, // wheat
    float3(229, 223, 174) / 255.0, // hay
    float3(185, 173, 118) / 255.0, // straw
    float3(173, 197, 139) / 255.0, // meadow
    float3(128, 171, 111) / 255.0, // leaf
    float3(150, 183, 128) / 255.0, // sage
    float3(109, 148, 110) / 255.0, // grove
    float3(114, 148, 119) / 255.0, // moss
    float3(171, 156, 151) / 255.0, // shale
    float3(196, 180, 171) / 255.0, // stone
    float3(214, 199, 187) / 255.0, // lightrock
    float3(79, 81, 91) / 255.0, // ink
    float3(101, 112, 120) / 255.0, // slate
    float3(157, 191, 194) / 255.0, // mist
    float3(135, 173, 181) / 255.0, // deeper
    float3(164, 201, 206) / 255.0, // shallow
    float3(125, 171, 184) / 255.0, // water
    float3(114, 141, 153) / 255.0, // pipe
    float3(156, 175, 177) / 255.0, // bluegray
    float3(184, 201, 200) / 255.0, // cloudblue
    float3(243, 193, 168) / 255.0, // skin
    float3(217, 149, 135) / 255.0, // skinshadow
    float3(135, 167, 173) / 255.0, // mountain
    float3(168, 189, 153) / 255.0, // ridge
    float3(199, 206, 156) / 255.0, // field
    float3(144, 174, 137) / 255.0, // pasture
    float3(114, 137, 118) / 255.0, // canopy
};

float3 NearestPaletteColor(float3 srgb)
{
    float3 nearest = QingxiPalette[0];
    float nearestDistance = 1e6;
    [unroll]
    for (int i = 0; i < 34; ++i)
    {
        float3 difference = srgb - QingxiPalette[i];
        float distance = dot(difference, difference);
        if (distance < nearestDistance)
        {
            nearestDistance = distance;
            nearest = QingxiPalette[i];
        }
    }
    return nearest;
}

#endif
