Shader "PunchHP/PunchHP"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Fx.cginc"
            half3 Read(float k) { half3 c = half3(fmod(k, 64), fmod(floor(k / 64), 64), floor(k / 4096)) / 63; return c * c; }
            float Heart(float2 p) { p.x = abs(p.x); p.y += 0.62; if (p.y + p.x > 1) return length(p - float2(0.25, 0.75)) - 0.35355; float2 a = p - float2(0, 1), b = p - 0.5 * max(p.x + p.y, 0); return sqrt(min(dot(a, a), dot(b, b))) * sign(p.x - p.y); }
            // a: fill, lost part, flash, heal.  b: width/height, segments, style (99 = flying piece), mirrored.  c: lost colour.  uv.zw: back and rim colours.
            half4 frag(V i) : SV_Target
            {
                float style = round(i.b.z); if (style > 90) { float d0 = min(min(i.a.x, i.a.y), i.a.z); float e = saturate(d0 / max(fwidth(d0), 1e-5)); return Finish(i.color.rgb, e, i); }
                float wide = i.b.x, seg = max(1, i.b.y), t = _FxTime, rimK = round(i.uv.w), dead = step(262144, rimK); half3 back = Read(round(i.uv.z)), rim = Read(rimK - dead * 262144), lost = i.c.rgb, col = i.color.rgb;
                float2 p = (i.uv.xy - 0.5) * float2(wide + 1, 2); if (i.b.w > 0.5) p.x = -p.x;                       // the bar is 1 high and starts at -wide/2
                float skew = style < 0.5 ? 0.42 : 0, X = p.x - p.y * skew, x = X / wide + 0.5, fill = i.a.x, ghost = i.a.y, d, pieces = 1; float2 b = abs(float2(X, p.y)) - float2(wide, 1) * 0.5;
                if (style == 1) d = -(length(max(b + 0.30, 0)) + min(max(b.x, b.y) + 0.30, 0) - 0.30); else if (style == 2) { b.y += 0.26; d = -max(b.x, b.y); } else d = -max(b.x, b.y);
                float fx = x, inner = d - 0.10, shine = 0;
                if (style == 3) { float c = x * seg, k = floor(c), f = frac(c), g = min(f, 1 - f) * wide / seg; pieces = Edge(g - 0.055); inner = min(d - 0.12, g - 0.055); }
                if (style == 4)
                {
                    float c = x * seg, k = clamp(floor(c), 0, seg - 1); float2 h = float2((c - k - 0.5) * wide / seg, p.y); float beat = 1 + 0.10 * pow(max(0, sin(t * 6 - k * 0.5)), 6) * step(k, fill * seg - 0.01); h /= 0.86 * beat; d = -Heart(h) * 0.86; inner = d - 0.075; fx = (k + saturate(h.x / 1.25 + 0.5)) / seg; shine = Edge(0.085 - length((h - float2(-0.26, 0.24)) * float2(1, 1.3)));
                }
                float a = Edge(d), in2 = Edge(inner), px = wide; half3 o = lerp(rim, back * (0.8 + 0.4 * step(0.5, frac(p.y * 3 + X * 1.5)) * step(style, 0.5)), in2);
                float inGhost = Edge((ghost - fx) * px) * step(0.001, ghost), inFill = Edge((fill - fx) * px) * step(0.001, fill); o = lerp(o, lost, in2 * inGhost);
                half3 f3 = col * (style == 2 ? lerp(0.72, 1.1, smoothstep(-0.25, 0.25, p.y)) : p.y > 0.08 ? 1.12 : 0.82); if (style < 0.5) f3 = lerp(f3, f3 * 1.25, step(0.62, frac(X * 0.55 - t * 0.35)));
                f3 = lerp(f3, 1, shine * 0.8); f3 = lerp(f3, 1, i.a.w * smoothstep(0.7, 0, abs(frac(fx * 0.8 - t * 1.3) - 0.5)) * 0.8); f3 = lerp(f3, 1, Edge(0.07 - abs((fill - fx) * px - 0.07)) * step(fill, 0.998) * step(style, 2.5) * 0.85); o = lerp(o, f3, in2 * inFill);
                o = lerp(o, 1, i.a.z * i.a.z * max(in2 * inFill, in2 * 0.35)); if (dead > 0.5) { float crack = abs(Noise(float2(X * 2.3, p.y * 2.6) + 7) - 0.5); o = lerp(o, rim, Edge(0.022 - crack)); }
                return Finish(o, a, i);
            }
            ENDCG
        }
    }
}
