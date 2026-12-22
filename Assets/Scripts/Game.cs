using UnityEngine;

public class Game : MonoBehaviour
{
    public enum Screen_ { Menu, Settings, Help, Play, Pause, Dead, Win }
    public static Game I;
    public Screen_ screen = Screen_.Menu;
    public float sensitivity = 1, danger;
    public AudioClip heart, creak, scream;
    AudioSource sfx;
    Camera cam;
    Transform level;
    Player player;
    int stage = 1;
    float endZ, deadTime;

    [RuntimeInitializeOnLoadMethod]
    static void Boot() { new GameObject("Game").AddComponent<Game>(); }

    void Awake()
    {
        I = this;
        Application.targetFrameRate = 60;
        cam = new GameObject("Cam").AddComponent<Camera>();
        cam.gameObject.AddComponent<AudioListener>();
        cam.fieldOfView = 70; cam.nearClipPlane = .1f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        heart = Art.Heart(); creak = Art.Creak(); scream = Art.Scream();
        sfx = gameObject.AddComponent<AudioSource>();
        var amb = gameObject.AddComponent<AudioSource>();
        amb.clip = Art.Drips(); amb.loop = true; amb.Play();
        sensitivity = PlayerPrefs.GetFloat("sens", 1);
        AudioListener.volume = PlayerPrefs.GetFloat("vol", 1);
        Load(1);
        screen = Screen_.Menu;
    }

    public void Sound(AudioClip c, float v = 1) { sfx.PlayOneShot(c, v); }

    void Box(Vector3 p, Vector3 s, Color c) { Art.Shape(PrimitiveType.Cube, level, p, s, c); }

    Platform Plat(float x, float z, float w, float d, Color c)
    {
        var o = Art.Shape(PrimitiveType.Cube, level, new Vector3(x, .1f, z), new Vector3(w, 1, d), c);
        return o.AddComponent<Platform>();
    }

    void Load(int n)
    {
        stage = n; danger = 0; Time.timeScale = 1;
        cam.transform.SetParent(null);
        if (level != null) { level.gameObject.SetActive(false); Destroy(level.gameObject); }
        level = new GameObject("Level").transform;

        float light = n == 3 ? .35f : n == 2 ? .65f : 1;
        var teal = new Color(.02f, .09f, .1f);
        RenderSettings.ambientLight = new Color(.18f, .3f, .32f) * light;
        RenderSettings.fog = true; RenderSettings.fogColor = teal * light;
        RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = n == 3 ? .06f : .035f;
        cam.backgroundColor = teal * light;

        var concrete = new Color(.35f, .4f, .4f);
        var wood = new Color(.3f, .18f, .09f);
        int count = 8 + n * 3;
        float z = 0, x = 0;
        Plat(0, 0, 16, 6, concrete);
        z = 3;
        var rnd = new System.Random(n * 11);
        for (int i = 0; i < count; i++)
        {
            float gap = 1.8f + (float)rnd.NextDouble() * (.3f + n * .2f);
            z += gap + 1.2f;
            x = Mathf.Clamp(x + (float)rnd.NextDouble() * 3 - 1.5f, -4, 4);
            var p = Plat(x, z, 2.4f, 2.4f, i % 2 == 0 ? concrete : wood);
            if (n >= 2 && i % 3 == 1) { p.moveRange = 1.4f; p.moveSpeed = .7f + n * .2f; }
            if (n == 3 && i % 3 != 1) p.sinks = true;
            z += 1.2f;
        }
        endZ = z + 2;
        Plat(0, endZ + 3, 16, 6, concrete);
        Art.Shape(PrimitiveType.Cube, level, new Vector3(0, 2, endZ + 5.8f), new Vector3(2, 2.8f, .2f), Color.green, true, true);

        float mid = (endZ + 3) / 2, len = endZ + 12;
        var wall = new Color(.08f, .22f, .24f);
        Box(new Vector3(-8.5f, 3, mid), new Vector3(1, 14, len), wall);
        Box(new Vector3(8.5f, 3, mid), new Vector3(1, 14, len), wall);
        Box(new Vector3(0, 3, -3.5f), new Vector3(18, 14, 1), wall);
        Box(new Vector3(0, 3, endZ + 6.5f), new Vector3(18, 14, 1), wall);
        Art.Shape(PrimitiveType.Cube, level, new Vector3(0, -.06f, mid), new Vector3(16, .1f, len), new Color(.005f, .03f, .035f), false);
        for (float l = 0; l < endZ; l += 9)
        {
            Art.Shape(PrimitiveType.Cube, level, new Vector3(-7.9f, 5, l), new Vector3(.1f, .15f, 2), Color.white * light, false, true);
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(level);
            lamp.transform.position = new Vector3(-6, 5, l);
            lamp.range = 13; lamp.intensity = 1.4f * light; lamp.color = new Color(.6f, 1, .95f);
        }

        player = new GameObject("Player").AddComponent<Player>();
        player.transform.SetParent(level);
        player.transform.position = new Vector3(0, .7f, 0);
        player.Init(cam);
        var m = new GameObject("Monster").AddComponent<Monster>();
        m.transform.SetParent(level);
        m.Init(player, 2.5f + n, 1.6f - n * .35f);
        screen = Screen_.Play;
    }

    public void Die(Transform monster)
    {
        screen = Screen_.Dead; deadTime = 0;
        Sound(scream);
        monster.position = cam.transform.position + cam.transform.forward * 1.7f;
        monster.rotation = Quaternion.LookRotation(-cam.transform.forward);
        var l = new GameObject("Flash").AddComponent<Light>();
        l.transform.SetParent(level);
        l.transform.position = cam.transform.position;
        l.color = new Color(1, .3f, .2f); l.range = 5;
    }

    void Update()
    {
        if (screen == Screen_.Dead) deadTime += Time.deltaTime;
        if (screen == Screen_.Play && player.transform.position.z > endZ + .5f && player.OnSafe) screen = Screen_.Win;
        if (Input.GetKeyDown(KeyCode.Escape) && screen == Screen_.Play) Pause(true);
    }

    void Pause(bool on) { screen = on ? Screen_.Pause : Screen_.Play; Time.timeScale = on ? 0 : 1; }

    bool Btn(int row, string text)
    {
        float h = Screen.height;
        return GUI.Button(new Rect(Screen.width / 2f - h * .3f, h * (.25f + row * .17f), h * .6f, h * .14f), text);
    }

    void Title(string text)
    {
        GUI.Label(new Rect(0, Screen.height * .04f, Screen.width, Screen.height * .2f), text);
    }

    void OnGUI()
    {
        float h = Screen.height;
        GUI.skin.button.fontSize = GUI.skin.label.fontSize = (int)(h / 18);
        GUI.skin.label.alignment = TextAnchor.MiddleCenter;
        switch (screen)
        {
            case Screen_.Menu:
                Title("THE DEEP POOL");
                if (Btn(0, "PLAY")) Load(1);
                if (Btn(1, "SETTINGS")) screen = Screen_.Settings;
                if (Btn(2, "HOW TO PLAY")) screen = Screen_.Help;
                if (Btn(3, "EXIT")) Application.Quit();
                break;
            case Screen_.Settings:
                Title("SETTINGS");
                if (Btn(0, "Look speed: " + sensitivity.ToString("0.0")))
                { sensitivity = sensitivity >= 2 ? .5f : sensitivity + .5f; PlayerPrefs.SetFloat("sens", sensitivity); }
                if (Btn(1, "Sound: " + (AudioListener.volume > 0 ? "ON" : "OFF")))
                { AudioListener.volume = AudioListener.volume > 0 ? 0 : 1; PlayerPrefs.SetFloat("vol", AudioListener.volume); }
                if (Btn(3, "BACK")) screen = Screen_.Menu;
                break;
            case Screen_.Help:
                Title("HOW TO PLAY");
                GUI.Label(new Rect(0, h * .2f, Screen.width, h * .5f), "Left side: drag to move\nRight side: drag to look\nRUN (hold) + JUMP\nReach the green door. Stay out of the water.");
                if (Btn(3, "BACK")) screen = Screen_.Menu;
                break;
            case Screen_.Play:
                GUI.Box(Player.JumpRect, ""); GUI.Label(Player.JumpRect, "JUMP");
                GUI.Box(Player.RunRect, ""); GUI.Label(Player.RunRect, "RUN");
                GUI.color = Color.Lerp(Color.green, Color.red, danger);
                GUI.Label(new Rect(0, 0, Screen.width, h * .1f), "STAGE " + stage + "   DANGER " + new string('|', 1 + (int)(danger * 10)));
                GUI.color = Color.white;
                if (GUI.Button(new Rect(Screen.width - h * .18f, h * .03f, h * .14f, h * .11f), "II")) Pause(true);
                break;
            case Screen_.Pause:
                Title("PAUSED");
                if (Btn(0, "RESUME")) Pause(false);
                if (Btn(1, "MENU")) { Time.timeScale = 1; screen = Screen_.Menu; }
                break;
            case Screen_.Dead:
                if (deadTime < 1.5f) break;
                Title("YOU WERE TAKEN");
                if (Btn(1, "RETRY")) Load(stage);
                if (Btn(2, "MENU")) screen = Screen_.Menu;
                break;
            case Screen_.Win:
                Title(stage < 3 ? "STAGE CLEAR" : "YOU ESCAPED");
                if (Btn(1, stage < 3 ? "NEXT STAGE" : "PLAY AGAIN")) Load(stage < 3 ? stage + 1 : 1);
                if (Btn(2, "MENU")) screen = Screen_.Menu;
                break;
        }
    }
}
