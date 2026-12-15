using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public float distance;
    public Rigidbody2D rb;
    public SpriteRenderer sprite;

    private float startX;
    private float direction = 1;
    private float stuckTimer;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        if (transform.position.x > startX + distance)
        {
            direction = -1;
        }
        else if (transform.position.x < startX - distance)
        {
            direction = 1;
        }

        if (direction > 0)
        {
            sprite.flipX = true;
        }
        else
        {
            sprite.flipX = false;
        }
    }

    void FixedUpdate()
    {
        if (rb.linearVelocityX * direction < speed * 0.5f)
        {
            stuckTimer += Time.fixedDeltaTime;
        }
        else
        {
            stuckTimer = 0;
        }

        if (stuckTimer > 0.1f)
        {
            direction = -direction;
            stuckTimer = 0;
        }

        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocityY);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();

            if (player.groundCheck.position.y > transform.position.y)
            {
                player.rb.linearVelocity = new Vector2(player.rb.linearVelocityX, player.jump);
                GameObject.Find("StompSound").GetComponent<AudioSource>().Play();
                Destroy(gameObject);
            }
            else
            {
                player.TakeDamage();
            }
        }
    }
}