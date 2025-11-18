using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{
    public static GameControl Instance;
    public GameObject gameOvertext;
    public Text scoreText;

    public bool gameOver = false;
    public float scrollSpeed = -1.5f;
    private int score = 0;

    // Start is called before the first frame update
    void Awake()
    {
        if (Instance == null)
            Instance = this;

        else if (Instance != this)
            Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver && Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    public void BirdDied()
    {
        gameOvertext.SetActive(true);
        gameOver = true;
    }

    public void BirdScored()
    {
        if (gameOver)
            return;

        score++;
        scoreText.text = "Score: " + score.ToString();
    }
}
