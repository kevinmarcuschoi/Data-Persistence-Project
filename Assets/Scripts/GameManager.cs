using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public TextMeshProUGUI scoreText;
    public float time = 30;
    public TextMeshProUGUI timerText;
    public bool isGameActive = true;
    public int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "Score: " + score;
    }

    // Update is called once per frame
    void Update()
    {
        time = time - Time.deltaTime;

        if (time < 0) isGameActive = false;
        else timerText.text = time.ToString("00");

        scoreText.text = "Score: " + score;
    }
}
