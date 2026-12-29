using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject obstacle;
    public Transform spawnPos;
    public TextMeshProUGUI scoreText;
    public GameObject titleScreen;
    public GameObject player;

    int score = 0;
    void Start()
    {
       
    }
    IEnumerator SpawnObstacles()
    {
        while(true)
        {
            float waitTime = Random.Range(0.5f, 2f);

            yield return new WaitForSeconds(waitTime);

            Instantiate(obstacle, spawnPos.position, Quaternion.identity);
        }
    }

    void ScoreUp()
    {
        score++;
        scoreText.text = score.ToString();
    }
    public void GameStart()
    {
        player.SetActive(true);
        titleScreen.SetActive(false);
        scoreText.text = score.ToString();
        StartCoroutine("SpawnObstacles");

        InvokeRepeating("ScoreUp", 2f, 1f);
    }
}
