using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PunchHP
{
    public enum BarStyle { Slanted, Chunky, Plain, Cells, Hearts }

    /// A health bar that takes punches. Each hit freezes for a moment, flashes, shakes, and knocks real pieces off the bar.
    [AddComponentMenu("UI/Effects/Punch Bar")]
    public class PunchBar : FxGraphic
    {
        public int Max = 100; public BarStyle Style; [Tooltip("Lost health, shown for a moment")] public Color Lost = Color.white; public Color Back = new Color(0.1f, 0.08f, 0.14f), Rim = Color.black, LowHealth = new Color(1, 0.2f, 0.2f);
        [Range(0, 2)] public float Punch = 1; [Tooltip("Cells or hearts")] public int Segments = 10; [Tooltip("Seconds the lost part stays")] public float Linger = 0.45f; [Tooltip("Fill from the right, for a second player")] public bool Mirror;
        public int Hp { get; private set; } public float Share => (float)Hp / Mathf.Max(1, Max); public event Action<int> Changed; public event Action Emptied;
        struct Shard { public Vector2 At, V; public float Turn, Spin, Age, Life; public Vector2 A, B, C; public Color Col; }
        readonly List<Shard> shards = new List<Shard>(); float fill = 1, ghost = 1, flash, wait, freeze, shake, surge, dead; Spring size = new Spring(1), tilt; Vector2 kick; Vector3 rest, restScale; Quaternion restTurn; bool placed;

        protected override void Awake() { base.Awake(); Hp = Max; }
        protected override void Start() { base.Start(); if (Application.isPlaying) { rest = transform.localPosition; restScale = transform.localScale; restTurn = transform.localRotation; placed = true; } }
        public void Fill() { Hp = Max; fill = ghost = 1; dead = 0; shards.Clear(); SetVerticesDirty(); }
        public void Heal(int n) { int was = Hp; Hp = Mathf.Min(Max, Hp + n); if (Hp == was) return; surge = 1; size.Speed += 1.6f * Punch; dead = 0; Changed?.Invoke(Hp - was); }
        /// Big hits feel bigger on their own: everything scales with the share of health taken.
        public void Hit(int damage)
        {
            if (damage <= 0 || Hp <= 0) return; float before = Share; int was = Hp; Hp = Mathf.Max(0, Hp - damage); float lost = before - Share, force = Mathf.Clamp01(0.25f + lost * 2.2f) * Punch;
            flash = 1; wait = Linger; freeze = 0.03f + 0.09f * force; shake = Mathf.Max(shake, force); size.Speed += 5.5f * force; tilt.Speed += (Mirror ? 130 : -130) * force; kick += new Vector2(Mirror ? 34 : -34, UnityEngine.Random.Range(-16f, 16f)) * force; Break(Share, before, force); fill = Share; ghost = Mathf.Max(ghost, before); Changed?.Invoke(Hp - was); if (Hp == 0) { Emptied?.Invoke(); Break(0, before, 1.6f); }
        }
        void Break(float from, float to, float force)
        {
            var r = rectTransform.rect; float w = (to - from) * r.width, h = r.height, cell = h * 0.5f; int nx = Mathf.Clamp(Mathf.CeilToInt(w / cell), 1, 14);
            for (int x = 0; x < nx; x++) for (int y = 0; y < 2; y++) for (int k = 0; k < 2; k++)
            {
                if (shards.Count > 110) return; float cw = w / nx, X = r.x + from * r.width + (x + 0.5f) * cw, Y = r.y + (y + 0.5f) * h / 2; if (Mirror) X = -X + r.center.x * 2; var j = UnityEngine.Random.insideUnitCircle * cell * 0.22f; float hx = Mathf.Min(cw, cell) * 0.62f, hy = h * 0.29f;
                var s = new Shard { At = new Vector2(X + (k == 0 ? -0.2f : 0.2f) * cw, Y), A = new Vector2(-hx, k == 0 ? hy : -hy) + j, B = new Vector2(hx, k == 0 ? hy : -hy) - j, C = new Vector2(k == 0 ? -hx * 0.6f : hx * 0.7f, k == 0 ? -hy : hy), Life = UnityEngine.Random.Range(0.55f, 1.05f), Spin = UnityEngine.Random.Range(-700f, 700f), Col = UnityEngine.Random.value < 0.4f ? Lost : (Color)color };
                s.V = new Vector2((Mirror ? 1 : -1) * UnityEngine.Random.Range(-260f, 420f), UnityEngine.Random.Range(180f, 860f)) * (0.55f + force * 0.7f); shards.Add(s);
            }
        }
        protected override void Tick(float dt)
        {
            if (freeze > 0) { freeze -= dt; SetVerticesDirty(); if (placed) transform.localPosition = rest + (Vector3)(UnityEngine.Random.insideUnitCircle * 9 * shake); return; }     // hit-stop
            fill = Mathf.Lerp(fill, Share, 1 - Mathf.Exp(-dt * (Share > fill ? 9 : 40))); if (wait > 0) wait -= dt; else ghost = Mathf.MoveTowards(ghost, fill, dt * (0.35f + (ghost - fill) * 5)); if (ghost < fill) ghost = fill;
            flash = Mathf.MoveTowards(flash, 0, dt * 6); surge = Mathf.MoveTowards(surge, 0, dt * 1.6f); shake = Mathf.MoveTowards(shake, 0, dt * 3.2f); kick = Vector2.Lerp(kick, Vector2.zero, 1 - Mathf.Exp(-dt * 11)); if (Hp == 0) dead = Mathf.MoveTowards(dead, 1, dt * 2);
            for (int i = shards.Count - 1; i >= 0; i--) { var s = shards[i]; s.Age += dt; s.V += Vector2.down * 2300 * dt; s.At += s.V * dt; s.Turn += s.Spin * dt; if (s.Age > s.Life) shards.RemoveAt(i); else shards[i] = s; }
            float low = Share < 0.3f && Hp > 0 ? Mathf.Pow(Mathf.Max(0, Mathf.Sin(Time.unscaledTime * Mathf.Lerp(9, 5, Share / 0.3f))), 8) * 0.035f : 0; size.Goal = 1; tilt.Goal = 0; tilt.Step(dt, 320, 13); float z = Mathf.Clamp(size.Step(dt, 480, 17), 0.8f, 1.35f) + low;
            if (placed) { float t = Time.unscaledTime * 38; transform.localPosition = rest + (Vector3)(kick + new Vector2(Mathf.PerlinNoise(t, 0) - 0.5f, Mathf.PerlinNoise(0, t) - 0.5f) * 44 * shake); transform.localScale = Vector3.Scale(restScale, new Vector3(1 + (z - 1) * 0.45f, z, 1)); transform.localRotation = restTurn * Quaternion.Euler(0, 0, Mathf.Clamp(tilt.Value, -7, 7)); } SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); var r = rectTransform.rect; float pad = r.height * 0.5f; bool on = Application.isPlaying; float low = on && Share < 0.3f && Hp > 0 ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10) : 0; var body = Color.Lerp(color, LowHealth, on && Share < 0.3f ? 0.75f + 0.25f * low : 0); body.a = color.a;
            Quad(vh, Grow(r, pad), body, new Vector4(on ? fill : 1, on ? ghost : 1, flash, surge), new Vector4(r.width / r.height, Segments, (int)Style, Mirror ? 1 : 0), Linear(Lost), Code(Back), Code(Rim) + (dead > 0.5f ? 262144 : 0));
            foreach (var s in shards)
            {
                int n = vh.currentVertCount; var q = Quaternion.Euler(0, 0, s.Turn); float a = Mathf.Clamp01((s.Life - s.Age) * 5); for (int k = 0; k < 3; k++) { var v = UIVertex.simpleVert; v.position = s.At + (Vector2)(q * (k == 0 ? s.A : k == 1 ? s.B : s.C)); var c = Color.Lerp(s.Col, Color.white, 1 - s.Age * 9); c.a = a * color.a; v.color = c; v.uv0 = default; v.uv1 = new Vector4(k == 0 ? 1 : 0, k == 1 ? 1 : 0, k == 2 ? 1 : 0, 0); v.uv2 = new Vector4(0, 0, 99, 0); vh.AddVert(v); } vh.AddTriangle(n, n + 1, n + 2);
            }
        }
        /// Squeezes a colour into one number, because the mesh has no more spare channels.
        static float Code(Color c) { var l = Linear(c); return Mathf.Floor(Mathf.Sqrt(l.x) * 63) + Mathf.Floor(Mathf.Sqrt(l.y) * 63) * 64 + Mathf.Floor(Mathf.Sqrt(l.z) * 63) * 4096; }
    }
}
