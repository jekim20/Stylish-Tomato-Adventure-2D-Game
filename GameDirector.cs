using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameDirector : MonoBehaviour
{
    GameObject Progressbar;
    float gameTime = 0f;
    float maxGameTime = 60f;
    public GameObject gameOverText;
    public GameObject gameSuceedText;
    bool isGameOver = false;
    public int heartnum = 0;
    GameObject hpGauge;
    GameObject tomato;

    void Start()
    {
        this.Progressbar = GameObject.Find("Progressbar");
        gameOverText.gameObject.SetActive(false);
        gameSuceedText.gameObject.SetActive(false);
        this.hpGauge = GameObject.Find("hpGauge");
        this.tomato = GameObject.Find("tomato");
    }


    void Update()
    {
        if (!GameTimeOver())
        {
            gameTime += Time.deltaTime;
            this.Progressbar.GetComponent<Image>().fillAmount = Mathf.Clamp01(1f - gameTime / maxGameTime);


            if (Progressbar.GetComponent<Image>().fillAmount <= 0f || hpGauge.GetComponent<Image>().fillAmount <= 0f)
            {
                
                isGameOver = true;
                Time.timeScale = 0f;
                gameOverText.gameObject.SetActive(true);
            }

            if(Progressbar.GetComponent<Image>().fillAmount > 0f && hpGauge.GetComponent<Image>().fillAmount > 0f && heartnum == 10)
            {
                Vector3 currentScale = tomato.transform.localScale;
                tomato.transform.localScale = new Vector3(0.1f, 0.1f, 1.0f);
                gameSuceedText.gameObject.SetActive(true);
                Time.timeScale = 0f;
                gameOverText.gameObject.SetActive(false);
            }
        }

        if (isGameOver == true)
        {
            Time.timeScale = 0f;
            gameOverText.gameObject.SetActive(true);
        }
        /*
        if (Time.timeScale == 0f)
        {
            gameOverText.gameObject.SetActive(true);
        }
        */
    }

    public bool GameTimeOver()
    {
        return gameTime >= maxGameTime;
    }

    public void SetisGameOver()
    {
        isGameOver = true;
    }

    public void DecreaseHp()
    {
        this.hpGauge.GetComponent<Image>().fillAmount -= 0.1f;
    }

    public void IncreaseHp()
    {
        this.hpGauge.GetComponent<Image>().fillAmount += 0.1f;
    }

    public void Decrease2Hp()
    {
        this.hpGauge.GetComponent<Image>().fillAmount -= 0.3f;
    }

    public void AddHeart()
    {
        heartnum++;
    }
}
