using UnityEngine;
using TMPro;

public class LevelTitle : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public string title;
    public float showTime;
    public float fadeTime;
    private float timer;

    void Start()
    {
        titleText.text = title;
        timer = 0;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > showTime)
        {
            float alpha = 1 - (timer - showTime) / fadeTime;

            if (alpha < 0)
            {
                alpha = 0;
            }

            titleText.color = new Color(titleText.color.r, titleText.color.g, titleText.color.b, alpha);
        }
    }
}