using System;
using UnityEngine;

public static class Art
{
    public static GameObject Shape(PrimitiveType type, Transform parent, Vector3 pos, Vector3 size, Color color, bool solid = true, bool glow = false)
    {
        var o = GameObject.CreatePrimitive(type);
        o.transform.SetParent(parent, false);
        o.transform.localPosition = pos;
        o.transform.localScale = size;
        var m = new Material(Resources.Load<Material>(glow ? "Glow" : "Lit"));
        m.color = color;
        o.GetComponent<Renderer>().material = m;
        if (!solid) { var c = o.GetComponent<Collider>(); c.enabled = false; UnityEngine.Object.Destroy(c); }
        return o;
    }

    static AudioClip Make(float seconds, Func<float, float> wave)
    {
        const int rate = 22050;
        var data = new float[(int)(rate * seconds)];
        for (int i = 0; i < data.Length; i++) data[i] = Mathf.Clamp(wave((float)i / rate), -1f, 1f);
        var clip = AudioClip.Create("s", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static readonly System.Random rng = new System.Random(7);
    static float Noise() { return (float)rng.NextDouble() * 2f - 1f; }
    static float Sin(float f, float t) { return Mathf.Sin(6.2832f * f * t); }

    public static AudioClip Drips() { return Make(5, t => { float d = t % 1.7f; return Sin(1400 - 2000 * d, d) * Mathf.Exp(-30 * d) * .4f + Sin(48, t) * .08f * Mathf.Abs(Sin(.2f, t)); }); }
    public static AudioClip Heart() { return Make(.5f, t => Sin(55, t) * (Mathf.Exp(-25 * t) + (t > .25f ? Mathf.Exp(-25 * (t - .25f)) : 0))); }
    public static AudioClip Creak() { return Make(.6f, t => Mathf.Sign(Sin(90 + 40 * Sin(3, t), t)) * .12f * Mathf.Sin(t / .6f * 3.14f)); }
    public static AudioClip Breath() { return Make(3, t => Noise() * .25f * Mathf.Pow(Mathf.Sin(t / 3f * 3.14f), 4)); }
    public static AudioClip Swim() { return Make(1, t => (Noise() * .2f + Sin(180 + 100 * Sin(7, t), t) * .2f) * Mathf.Abs(Sin(2, t))); }
    public static AudioClip Scream() { return Make(1.5f, t => (Noise() * .5f + Mathf.Sign(Sin(220 - 80 * t, t)) * .5f) * Mathf.Min(1, (1.5f - t) * 2)); }
}
