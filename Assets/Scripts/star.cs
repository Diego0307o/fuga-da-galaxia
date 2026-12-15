using UnityEngine;
using UnityEngine.SceneManagement;

public class star : MonoBehaviour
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
            GameObject.Find("CoinSound").GetComponent<AudioSource>().Play();
            GameManager.score += 1;
            GameManager.collectedItems.Add(itemId);
            Destroy(gameObject);
        }
    }
}