using UnityEngine;
using UnityEngine.SceneManagement;

public class Heart : MonoBehaviour
{
    private string itemId;

    void Start()
    {
        itemId = SceneManager.GetActiveScene().name + transform.position;

        if (GameManager.collectedItems.Contains(itemId))
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (GameManager.lives < 3)
            {
                GameManager.lives += 1;
                GameObject.Find("HealSound").GetComponent<AudioSource>().Play();
                GameManager.collectedItems.Add(itemId);
                Destroy(gameObject);
            }
        }
    }
}