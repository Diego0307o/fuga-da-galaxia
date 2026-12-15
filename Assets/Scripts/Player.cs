using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed;
    public float runSpeed;
    public float climbSpeed;
    public float jump;
    private float move;
    private float climb;
    private bool isOnFloor;
    private bool isMoving;
    private bool isRunning;
    private bool onLadder;
    private bool isClimbing;
    private bool isHurt;
    private float gravityNormal;
    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;

    private AudioSource jumpSound;
    private AudioSource hurtSound;

    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.6f, 0.1f);
    public LayerMask groundLayer;
    private bool jumpPressed;

    public float knockback;
    public float invincibleTime;
    private float invincibleTimer;

    public float hitTime;
    private float hitTimer;

    void Start()
    {
        jumpSound = GameObject.Find("JumpSound").GetComponent<AudioSource>();
        hurtSound = GameObject.Find("HurtSound").GetComponent<AudioSource>();
        gravityNormal = rb.gravityScale;
    }

    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");
        climb = Input.GetAxisRaw("Vertical");
        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetButtonDown("Jump"))
        {
            jumpPressed = true;
        }

        if (onLadder && climb != 0)
        {
            isClimbing = true;
        }

        if (!onLadder)
        {
            isClimbing = false;
        }

        if (move > 0)
        {
            isMoving = true;
            sprite.flipX = false;
        }
        else if (move < 0)
        {
            isMoving = true;
            sprite.flipX = true;
        }
        else
        {
            isMoving = false;
        }

        if (invincibleTimer > 0)
        {
            invincibleTimer -= Time.deltaTime;
            sprite.color = new Color(1f, 1f, 1f, 0.5f);
        }
        else
        {
            sprite.color = new Color(1f, 1f, 1f, 1f);
        }

        if (hitTimer > 0)
        {
            hitTimer -= Time.deltaTime;
            isHurt = true;
        }
        else
        {
            isHurt = false;
        }

        anim.SetBool("isMoving", isMoving);
        anim.SetBool("isOnFloor", isOnFloor);
        anim.SetBool("isClimbing", isClimbing);
        anim.SetBool("isHurt", isHurt);
    }

    void FixedUpdate()
    {
        isOnFloor = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);

        if (isClimbing)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(move * speed, climb * climbSpeed);
        }
        else
        {
            rb.gravityScale = gravityNormal;

            if (isRunning)
            {
                rb.linearVelocity = new Vector2(move * runSpeed, rb.linearVelocityY);
            }
            else
            {
                rb.linearVelocity = new Vector2(move * speed, rb.linearVelocityY);
            }
        }

        if (jumpPressed && (isOnFloor || isClimbing))
        {
            isClimbing = false;
            rb.gravityScale = gravityNormal;
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jump);
            jumpSound.Play();
        }
        jumpPressed = false;
    }

    public void TakeDamage()
    {
        if (invincibleTimer > 0)
        {
            return;
        }

        GameManager.lives -= 1;
        hurtSound.Play();

        if (GameManager.lives <= 0)
        {
            GameManager.lives = 3;
            GameManager.score = 0;
            GameManager.collectedItems.Clear();
            SceneManager.LoadScene("GameOver");
            return;
        }

        invincibleTimer = invincibleTime;
        hitTimer = hitTime;
        isClimbing = false;
        rb.linearVelocity = new Vector2(rb.linearVelocityX, knockback);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Hazard")
        {
            TakeDamage();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ladder")
        {
            onLadder = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ladder")
        {
            onLadder = false;
        }
    }

    void OnDrawGizmos()
    {
        if (groundCheck == null)
        {
            return;
        }

        if (isOnFloor == true)
        {
            Gizmos.color = Color.green;
        }
        else
        {
            Gizmos.color = Color.red;
        }

        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}