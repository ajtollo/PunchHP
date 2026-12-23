using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PunchHP
{
    /// Damage numbers that slam in, hang for a beat, then fall away. Bigger hits make bigger numbers. Reuses its texts.
    [AddComponentMenu("UI/Effects/Hit Numbers")]
    public class HitNumbers : MonoBehaviour
    {
        public TMP_FontAsset Font; public Material FontMaterial; public float Size = 90; public Color Damage = Color.white, Big = new Color(1, 0.8f, 0.2f), Heal = new Color(0.5f, 1, 0.6f);
        class Num { public TextMeshProUGUI T; public Vector2 At, V; public float Age = 9, Scale, Tilt; } readonly List<Num> pool = new List<Num>(); int next;
        /// power 0 to 1: how heavy it should feel.
        public void Show(int amount, float power, Vector2 at)
        {
            if (pool.Count < 14) { var t = new GameObject("number", typeof(RectTransform)).AddComponent<TextMeshProUGUI>(); t.transform.SetParent(transform, false); t.raycastTarget = false; t.alignment = TextAlignmentOptions.Center; t.textWrappingMode = TextWrappingModes.NoWrap; pool.Add(new Num { T = t }); next = pool.Count - 1; } else next = (next + 1) % pool.Count;
            var n = pool[next]; if (Font) n.T.font = Font; if (FontMaterial) n.T.fontSharedMaterial = FontMaterial; n.T.fontSize = Size; n.T.text = amount > 0 ? "+" + amount : (-amount).ToString(); n.T.color = amount > 0 ? Heal : Color.Lerp(Damage, Big, power * 1.3f); n.Scale = Mathf.Lerp(0.7f, 2.1f, power); n.At = at + Random.insideUnitCircle * 60; n.V = new Vector2(Random.Range(-190f, 190f), Mathf.Lerp(340, 560, power)); n.Tilt = Random.Range(-14f, 14f); n.Age = 0; n.T.transform.SetAsLastSibling(); n.T.gameObject.SetActive(true); Place(n);
        }
        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.04f); foreach (var n in pool) { if (n.Age > 1.3f) { if (n.T.gameObject.activeSelf) n.T.gameObject.SetActive(false); continue; } n.Age += dt; if (n.Age > 0.12f) { n.V += Vector2.down * 1300 * dt; n.At += n.V * dt; } Place(n); }
        }
        static void Place(Num n) { float t = n.Age, s = t < 0.09f ? Mathf.Lerp(2.6f, 0.82f, t / 0.09f) : 1 - Mathf.Exp(-(t - 0.09f) * 13) * Mathf.Cos((t - 0.09f) * 34) * 0.18f; n.T.rectTransform.anchoredPosition = n.At; n.T.rectTransform.localScale = Vector3.one * s * n.Scale; n.T.rectTransform.localEulerAngles = new Vector3(0, 0, n.Tilt); n.T.alpha = Mathf.Clamp01((1.15f - t) * 5); }
    }
}
