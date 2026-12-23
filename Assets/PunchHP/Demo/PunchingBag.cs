using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PunchHP.Demo
{
    /// A boxing gym: hit the bag, and its health bar takes the punch too.
    public class PunchingBag : MonoBehaviour, ITour
    {
        [Serializable] public class Style { public string Name; public BarStyle Bar; public Color Wall, Fill, Lost, Back, Rim, Low, Ink; public int Segments; }
        public Style[] Looks; public PunchBar Bar; public HitNumbers Numbers; public RectTransform Bag, Glove; public Button[] Punches; public Button Heal, Look; public TMP_Text LookName, Count, Shout; public Camera Cam; public Image Floor, Burst; int look; Spring swing, squash = new Spring(1); float glove = 1, wait, burst; Vector2 gloveFrom, gloveTo; int[] power = { 6, 14, 34 };
        void Start()
        {
            for (int i = 0; i < Punches.Length; i++) { int k = i; Punches[i].onClick.AddListener(() => Hit(k)); } Heal.onClick.AddListener(() => { if (Bar.Hp == 0) { Bar.Fill(); Shout.text = "Round 2!"; } else Bar.Heal(25); }); Look.onClick.AddListener(() => SetLook((look + 1) % Looks.Length));
            Bar.Changed += n => { float f = Mathf.Clamp01(-n / 34f); Numbers.Show(n, n > 0 ? 0.3f : f, new Vector2(0, 40)); Count.text = Bar.Hp + " / " + Bar.Max; }; Bar.Emptied += () => Shout.text = "K.O.!"; Count.text = Bar.Hp + " / " + Bar.Max; SetLook(0);
        }
        public void Hit(int k) { if (Bar.Hp <= 0) return; Shout.text = ""; int side = UnityEngine.Random.value < 0.5f ? -1 : 1; gloveFrom = new Vector2(side * 760, -260); gloveTo = new Vector2(side * 120, -30 + UnityEngine.Random.Range(-60, 60)); glove = 0; Glove.localScale = new Vector3(-side, 1, 1) * (0.75f + k * 0.28f); StartCoroutine(Land(k, side)); }
        IEnumerator Land(int k, int side) { yield return new WaitForSecondsRealtime(0.07f); Bar.Hit(power[k] + UnityEngine.Random.Range(0, 4)); swing.Speed += -side * (110 + 170 * k); squash.Speed -= 3 + 3 * k; burst = 1; Burst.rectTransform.anchoredPosition = gloveTo + new Vector2(0, 0); Burst.rectTransform.localEulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(0, 90)); Burst.rectTransform.sizeDelta = Vector2.one * (260 + 190 * k); }
        public void SetLook(int k) { look = k; var s = Looks[k]; LookName.text = "Look: " + s.Name; Bar.Style = s.Bar; Bar.color = s.Fill; Bar.Lost = s.Lost; Bar.Back = s.Back; Bar.Rim = s.Rim; Bar.LowHealth = s.Low; Bar.Segments = s.Segments; Cam.backgroundColor = s.Wall; Count.color = Shout.color = s.Ink; Floor.color = Color.Lerp(s.Wall, Color.black, 0.28f); }
        void Update()
        {
            float dt = Time.unscaledDeltaTime; swing.Goal = 0; squash.Goal = 1; Bag.localEulerAngles = new Vector3(0, 0, Mathf.Clamp(swing.Step(dt, 42, 2.2f), -42, 42)); float s = Mathf.Clamp(squash.Step(dt, 420, 16), 0.72f, 1.25f); Bag.localScale = new Vector3(s, 2 - s, 1);
            glove += dt / 0.28f; float reach = glove < 0.28f ? glove / 0.28f : Mathf.Clamp01(1 - (glove - 0.42f) / 0.5f); Glove.anchoredPosition = Vector2.Lerp(gloveFrom, gloveTo, reach); Glove.gameObject.SetActive(glove < 1); burst = Mathf.MoveTowards(burst, 0, dt * 5.5f); Burst.color = new Color(1, 1, 1, burst > 0.05f ? 1 : 0); Burst.rectTransform.localScale = Vector3.one * (1.15f - burst * 0.45f);
        }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            WaitForSecondsRealtime W(float s) => new WaitForSecondsRealtime(s); yield return shot("PunchHP-1-ready"); Hit(1); yield return W(0.5f); Hit(2); yield return W(0.26f); yield return shot("PunchHP-2-haymaker"); yield return W(0.9f); Hit(2); yield return W(0.6f); Hit(2); yield return W(0.35f); yield return shot("PunchHP-3-ko"); yield return W(0.8f);
            if (Bar.Hp != 0) Debug.LogError("the bag should be out, has " + Bar.Hp); for (int k = 1; k < Looks.Length; k++) { SetLook(k); Bar.Fill(); Shout.text = ""; yield return W(0.2f); Hit(1); yield return W(0.45f); Hit(2); yield return W(0.28f); yield return shot("PunchHP-look-" + Looks[k].Name.Replace(" ", "-")); yield return W(0.9f); }
            Hit(1); yield return W(0.5f); Hit(1); yield return W(0.9f); yield return shot("PunchHP-4-low"); Heal.onClick.Invoke(); yield return W(0.25f); yield return shot("PunchHP-5-heal");
        }
    }
}
