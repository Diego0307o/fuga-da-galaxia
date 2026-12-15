using UnityEngine;

public class Bee : MonoBehaviour
{
    public float speed;
    public float distance;

    private float startY;
    private float direction = 1;

    void Start()
    {
        startY = transform.position.y;
    }

    void Update()
    {
        if (transform.position.y > startY + distance)
        {
            direction = -1;
        }
        else if (transform.position.y < startY - distance)
        {
            direction = 1;
        }

        transform.position = transform.position + new Vector3(0, direction * speed * Time.deltaTime, 0);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Player>().TakeDamage();
        }
    }
}