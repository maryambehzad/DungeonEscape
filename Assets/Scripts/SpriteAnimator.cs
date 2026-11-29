using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    public float idleSpeed = 2f;
    public float idleAmount = 0.02f;
    public float walkSpeed = 10f;
    public float walkAmount = 0.04f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector3 startScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        startScale = transform.localScale;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (rb == null || sr == null) return;

        float wave;
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            wave = Mathf.Abs(Mathf.Sin(Time.time * walkSpeed)) * walkAmount;
        }
        else
        {
            wave = Mathf.Sin(Time.time * idleSpeed) * idleAmount;
        }

        transform.localScale = new Vector3(startScale.x, startScale.y * (1f + wave), startScale.z);

        if (rb.linearVelocity.x > 0.1f) sr.flipX = false;
        if (rb.linearVelocity.x < -0.1f) sr.flipX = true;
    }
}