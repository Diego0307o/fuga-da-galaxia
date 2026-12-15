using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public static int score;
    public static int lives = 3;
    public static List<string> collectedItems = new List<string>();

    private TextMeshProUGUI scoreText;

    public Sprite heartFull;
    public Sprite heartEmpty;
    private Image heart1;
    private Image heart2;
    private Image heart3;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        GameObject textObj = GameObject.Find("ScoreText");
        if (textObj == null)
        {
            return;
        }

        scoreText = textObj.GetComponent<TextMeshProUGUI>();
        scoreText.text = score.ToString();
        
        heart1 = GameObject.Find("Heart1").GetComponent<Image>();
        heart2 = GameObject.Find("Heart2").GetComponent<Image>();
        heart3 = GameObject.Find("Heart3").GetComponent<Image>();

        if (lives >= 1)
        {
            heart1.sprite = heartFull;
        }
        else
        {
            heart1.sprite = heartEmpty;
        }

        if (lives >= 2)
        {
            heart2.sprite = heartFull;
        }
        else
        {
            heart2.sprite = heartEmpty;
        }

        if (lives >= 3)
        {
            heart3.sprite = heartFull;
        }
        else
        {
            heart3.sprite = heartEmpty;
        }
    }
}