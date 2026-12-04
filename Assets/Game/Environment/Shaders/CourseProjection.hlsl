// World space projection from three sides, shared by the course's triplanar shaders.
#ifndef HAULHOP_COURSE_PROJECTION_INCLUDED
#define HAULHOP_COURSE_PROJECTION_INCLUDED

half3 TriplanarWeights(float3 normalWS)
{
    half3 weights = pow(abs(normalWS), 4);
    return weights / (weights.x + weights.y + weights.z);
}

// Whiteout blend: each projection's tangent normal is added onto the geometry normal in that plane's axes.
half3 TriplanarNormal(TEXTURE2D_PARAM(map, smp), float2 uvX, float2 uvY, float2 uvZ, float3 n, half3 weights, half strength)
{
    half3 x = UnpackNormalScale(SAMPLE_TEXTURE2D(map, smp, uvX), strength);
    half3 y = UnpackNormalScale(SAMPLE_TEXTURE2D(map, smp, uvY), strength);
    half3 z = UnpackNormalScale(SAMPLE_TEXTURE2D(map, smp, uvZ), strength);
    x = half3(x.xy + n.zy, abs(x.z) * n.x);
    y = half3(y.xy + n.xz, abs(y.z) * n.y);
    z = half3(z.xy + n.xy, abs(z.z) * n.z);
    return normalize(x.zyx * weights.x + y.xzy * weights.y + z.xyz * weights.z);
}

half4 Triplanar(TEXTURE2D_PARAM(map, smp), float2 uvX, float2 uvY, float2 uvZ, half3 weights)
{
    return SAMPLE_TEXTURE2D(map, smp, uvX) * weights.x
         + SAMPLE_TEXTURE2D(map, smp, uvY) * weights.y
         + SAMPLE_TEXTURE2D(map, smp, uvZ) * weights.z;
}

#endif
