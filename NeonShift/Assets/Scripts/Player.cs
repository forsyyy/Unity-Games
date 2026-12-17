using UnityEngine;

public class Player : MonoBehaviour
{
    public GameManager game;
    public float speed = 4;
    Rigidbody2D body;
    Animator animator;
    SpriteRenderer view;
    float horizontal;
    bool jump;
    float safeUntil;
    [System.NonSerialized] public bool testing;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        view = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!game.Playing || testing) return;
        Move(Input.GetAxisRaw("Horizontal"), Input.GetKeyDown(KeyCode.Space));
        view.color = Time.time < safeUntil ? new Color(1,.4f,.5f) : Color.white;
    }

    public void Move(float axis, bool requestJump)
    {
        horizontal = axis;
        jump |= requestJump;
        if (axis != 0) view.flipX = axis < 0;
        animator.SetBool("Walking", axis != 0);
    }

    void FixedUpdate()
    {
        body.linearVelocityX = horizontal * speed;
        if (jump && body.IsTouching(new ContactFilter2D {
            useNormalAngle=true, minNormalAngle=60, maxNormalAngle=120, useTriggers=false }))
            body.linearVelocityY = 9.6f;
        jump = false;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Patrol>())
        {
            if (Time.time < safeUntil) return;
            safeUntil = Time.time + 1.4f;
            game.Damage();
        }
        else if (other.GetComponent<Battery>())
        {
            other.gameObject.SetActive(false);
            game.Collect();
        }
    }
}







