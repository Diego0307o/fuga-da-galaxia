using UnityEngine;

public class Key : MonoBehaviour
{
    public GameObject lockWall;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameObject.Find("UnlockSound").GetComponent<AudioSource>().Play();
            Destroy(lockWall);
            Destroy(gameObject);
        }
    }
}