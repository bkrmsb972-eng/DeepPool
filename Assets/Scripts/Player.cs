using UnityEngine;

public class Player : MonoBehaviour
{
    public bool OnSafe { get; private set; }
    public bool InWater { get { return transform.position.y < 0.05f; } }
    CharacterController cc;
    Transform cam;
    Platform ground, last;
    float vy, pitch;
    int moveId = -1, lookId = -1;
    Vector2 origin, stick;

    public static Rect JumpRect { get { float h = Screen.height; return new Rect(Screen.width - h * .27f, h * .70f, h * .23f, h * .23f); } }
    public static Rect RunRect { get { float h = Screen.height; return new Rect(Screen.width - h * .54f, h * .76f, h * .23f, h * .18f); } }

    public void Init(Camera c)
    {
        cc = gameObject.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = .35f; cc.center = new Vector3(0, .9f, 0);
        cam = c.transform;
        cam.SetParent(transform, false);
        cam.localPosition = new Vector3(0, 1.6f, 0);
        cam.localRotation = Quaternion.identity;
    }

    void LateUpdate()
    {
        if (Game.I.screen != Game.Screen_.Play) { moveId = lookId = -1; stick = Vector2.zero; return; }
        bool jump = Input.GetKeyDown(KeyCode.Space), run = false;
        foreach (var t in Input.touches)
        {
            var gui = new Vector2(t.position.x, Screen.height - t.position.y);
            if (RunRect.Contains(gui)) run = true;
            if (t.phase == TouchPhase.Began)
            {
                if (JumpRect.Contains(gui)) jump = true;
                else if (!RunRect.Contains(gui))
                {
                    if (t.position.x < Screen.width * .4f) { moveId = t.fingerId; origin = t.position; }
                    else lookId = t.fingerId;
                }
            }
            bool ended = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            if (t.fingerId == moveId)
            {
                stick = Vector2.ClampMagnitude((t.position - origin) / (Screen.height * .15f), 1);
                if (ended) { moveId = -1; stick = Vector2.zero; }
            }
            if (t.fingerId == lookId)
            {
                float k = Game.I.sensitivity * 120f / Screen.height;
                transform.Rotate(0, t.deltaPosition.x * k, 0);
                pitch = Mathf.Clamp(pitch - t.deltaPosition.y * k, -80, 80);
                cam.localEulerAngles = new Vector3(pitch, 0, 0);
                if (ended) lookId = -1;
            }
        }

        RaycastHit hit;
        ground = null;
        if (vy <= 0 && Physics.Raycast(transform.position + Vector3.up * .3f, Vector3.down, out hit, .55f))
            ground = hit.collider.GetComponent<Platform>();
        OnSafe = ground != null && !InWater;
        if (ground != null)
        {
            ground.Stand();
            cc.Move(ground.Delta);
            if (ground != last) { Game.I.Sound(Game.I.creak); last = ground; }
        }

        bool swimming = InWater;
        float speed = swimming ? 2f : run ? 6.5f : 4f;
        Vector3 move = transform.TransformDirection(new Vector3(stick.x, 0, stick.y)) * speed;
        if (cc.isGrounded && vy < 0) vy = -2;
        if (jump && (cc.isGrounded || swimming)) vy = swimming ? 8.8f : 7.5f;
        vy -= 20 * Time.deltaTime;
        if (swimming && transform.position.y < -1f && vy < 0) vy = 0;
        move.y = vy;
        cc.Move(move * Time.deltaTime);
    }
}
