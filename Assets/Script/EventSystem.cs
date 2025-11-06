using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EventSystem : MonoBehaviour
{
    [SerializeField]GameManager gameManager;

    public AudioClip sound1;
    public AudioSource audioSource;


    [Header("ÉXÉRÉA")]
    public int score;
    public float gameTimer;
    private void Awake()
    {
        gameManager.Load();
        gameManager.gameOver = gameManager.pause = false;
        gameTimer = 10f;
    }

    private void Update()
    {
        if (!gameManager.pause & !gameManager.gameOver)
        {
            gameTimer -= 1f * Time.deltaTime;
            if (gameTimer <= 0f && !gameManager.gameOver)
            {
                gameTimer = 0f;
                gameManager.gameOver = true;
                gameManager.point = score;
                gameManager.sumPoint += score;
                gameManager.gamePlay += 1f;
                if (score > gameManager.maxPoint)
                {
                    gameManager.maxPoint = score;
                }


                gameManager.Save();
                return;
                
            }

        }
    }

    public void addScore()
    {
        if (gameTimer > 0f)
        {
            audioSource.PlayOneShot(sound1);
            score += 1;
        }
    }

    public void SceneChange()
    {
         SceneManager.LoadScene("MainScene");
    }

    public void SceneTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void ResetD()
    {
        gameManager.ResetData();
        SceneChange();
    }
}
