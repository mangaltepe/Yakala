using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public List<GameObject> Targets;

    public GameObject titlescreen;
    public TextMeshProUGUI scoreboard;
    public bool İsGameOver;
    public TextMeshProUGUI gameover;
    public Button Restart;
    private int score;
    private float delay=1.0f;
    public TextMeshProUGUI scoretext;

    public void StartGame(int a)
    {
        
        İsGameOver = true;
        delay /= a;
        scoretext.gameObject.SetActive(true);
        StartCoroutine(Spawndelay(delay));
        score = 0;
        titlescreen.gameObject.SetActive(false);
        UptadeScore(0);
    }

    IEnumerator Spawndelay(float b)
    {
        
        while (İsGameOver)
        {
            yield return new WaitForSeconds(b);
            int index = Random.Range(0, Targets.Count);
            Instantiate(Targets[index]);

        }

    }
    

    public void UptadeScore(int addtoscore)
    {
        score += addtoscore;
        scoreboard.text = "Score: " + score;

    }

    public void GameOver()
    {
        gameover.gameObject.SetActive(true);
        Restart.gameObject.SetActive(true);
        İsGameOver = false;
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }




    public void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    
}
