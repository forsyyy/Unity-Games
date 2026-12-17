using UnityEngine;

public class Patrol : MonoBehaviour
{
    Rigidbody2D body;
    float center;
    float speed = 2;
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        center = body.position.x;
    }

    void FixedUpdate()
    {
        if (Mathf.Abs(body.position.x - center) >= 2.3f &&
            (body.position.x - center) * speed > 0)
        {
            speed = -speed;
            GetComponent<SpriteRenderer>().flipX = speed < 0;
        }
        body.MovePosition(body.position + Vector2.right * speed * Time.fixedDeltaTime);
    }
}






