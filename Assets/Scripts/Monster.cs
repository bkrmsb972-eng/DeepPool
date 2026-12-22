using UnityEngine;

public class Monster : MonoBehaviour
{
    public enum State { Safe, Detected, Chase, Attack, Hidden }
    public State state = State.Safe;
    Player player;
    float speed, reaction, timer, beat;
    AudioSource breath, swim;
    Transform[] tail = new Transform[7];

    public void Init(Player p, float chaseSpeed, float delay)
    {
        player = p; speed = chaseSpeed; reaction = delay;
        transform.position = new Vector3(0, -9, 10);
        var model = Resources.Load<GameObject>("Monster");
        if (model != null) Instantiate(model, transform, false); else BuildBody();
        breath = Loop(Art.Breath()); swim = Loop(Art.Swim());
    }

    AudioSource Loop(AudioClip c)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.clip = c; s.loop = true; s.volume = 0; s.Play();
        return s;
    }

    GameObject Part(PrimitiveType t, Vector3 pos, Vector3 size, Color c, bool glow = false)
    {
        return Art.Shape(t, transform, pos, size, c, false, glow);
    }

    void BuildBody()
    {
        var skin = new Color(.06f, .09f, .08f);
        var bone = new Color(.8f, .78f, .65f);
        Part(PrimitiveType.Sphere, new Vector3(0, .25f, 0), new Vector3(1.5f, .9f, 1.7f), skin);
        Part(PrimitiveType.Sphere, new Vector3(0, -.55f, .25f), new Vector3(1.2f, .35f, 1.5f), skin);
        Part(PrimitiveType.Sphere, new Vector3(0, -.2f, .2f), new Vector3(1, .6f, 1), new Color(.2f, 0, 0));
        Part(PrimitiveType.Cube, new Vector3(0, .85f, .2f), new Vector3(.18f, .7f, .25f), bone).transform.localEulerAngles = new Vector3(-25, 0, 0);
        for (int s = -1; s <= 1; s += 2)
        {
            Part(PrimitiveType.Sphere, new Vector3(.38f * s, .38f, .75f), Vector3.one * .18f, new Color(1, .85f, .2f), true);
            Part(PrimitiveType.Capsule, new Vector3(1.15f * s, -.2f, 0), new Vector3(.3f, .8f, .3f), skin).transform.localEulerAngles = new Vector3(0, 0, 70 * s);
        }
        for (int i = 0; i < 7; i++)
        {
            float x = -.45f + i * .15f;
            Part(PrimitiveType.Cube, new Vector3(x, -.05f, .84f), new Vector3(.07f, .25f, .07f), bone);
            Part(PrimitiveType.Cube, new Vector3(x, -.45f, .9f), new Vector3(.07f, .2f, .07f), bone);
            tail[i] = Part(PrimitiveType.Sphere, new Vector3(0, 0, -1 - i * .65f), Vector3.one * (1 - i * .12f), skin).transform;
        }
    }

    void Set(State s) { state = s; timer = 0; }

    void MoveTo(Vector3 target, float v)
    {
        var dir = target - transform.position;
        transform.position = Vector3.MoveTowards(transform.position, target, v * Time.deltaTime);
        dir.y = 0;
        if (dir.sqrMagnitude > .1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 5 * Time.deltaTime);
    }

    void Update()
    {
        if (state == State.Attack || Game.I.screen != Game.Screen_.Play) { breath.volume = swim.volume = 0; return; }
        timer += Time.deltaTime;
        Vector3 p = player.transform.position;
        switch (state)
        {
            case State.Safe:
                MoveTo(new Vector3(p.x + Mathf.Sin(Time.time * .6f) * 5, -5, p.z + Mathf.Cos(Time.time * .6f) * 5), 4);
                if (player.InWater) { Set(State.Detected); Game.I.Sound(Game.I.scream, .35f); }
                break;
            case State.Detected:
                if (player.OnSafe) Set(State.Hidden);
                else if (timer > reaction) Set(State.Chase);
                break;
            case State.Chase:
                if (player.OnSafe) { Set(State.Hidden); break; }
                var goal = new Vector3(p.x, -.4f, p.z);
                MoveTo(goal, speed);
                if (player.InWater && Vector3.Distance(transform.position, goal) < 1.4f) { Set(State.Attack); Game.I.Die(transform); }
                break;
            case State.Hidden:
                MoveTo(new Vector3(p.x, -8, p.z + 8), 5);
                if (player.InWater) Set(State.Detected);
                else if (timer > 2) Set(State.Safe);
                break;
        }
        for (int i = 0; i < 7; i++)
            if (tail[i] != null) tail[i].localPosition = new Vector3(Mathf.Sin(Time.time * 5 - i * .7f) * .1f * i, 0, -1 - i * .65f);

        float near = Mathf.Clamp01(1 - Vector3.Distance(transform.position, p) / 14);
        Game.I.danger = state == State.Chase ? 1 : near;
        breath.volume = near;
        swim.volume = state == State.Chase ? .8f : near * .25f;
        beat -= Time.deltaTime;
        if (beat <= 0 && Game.I.danger > .25f) { Game.I.Sound(Game.I.heart); beat = Mathf.Lerp(1.3f, .45f, Game.I.danger); }
    }
}
