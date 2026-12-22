using UnityEngine;

public class Platform : MonoBehaviour
{
    public float moveRange, moveSpeed;
    public bool sinks;
    public Vector3 Delta { get; private set; }
    Vector3 home;
    float stood, age, sunk;

    void Start() { home = transform.position; }

    public void Stand() { if (sinks) stood += Time.deltaTime; }

    void Update()
    {
        age += Time.deltaTime;
        if (stood > .8f) { stood += Time.deltaTime; sunk += Time.deltaTime * .45f; }
        var next = home + new Vector3(Mathf.Sin(age * moveSpeed) * moveRange, -sunk, 0);
        Delta = next - transform.position;
        transform.position = next;
    }
}
