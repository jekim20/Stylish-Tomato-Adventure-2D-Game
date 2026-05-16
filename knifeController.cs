using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class knifeController : MonoBehaviour
{
    GameObject tomato;

    void Start()
    {
        this.tomato = GameObject.Find("tomato");
    }

    void Update()
    {
        if (tomato == null)
        {
            Time.timeScale = 0f;
            return;
        }
            

        Vector2 p1 = transform.position;
        Vector2 p2 = this.tomato.transform.position;
        Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 0.5f;
        float r2 = 1.0f;

        transform.Translate(0, -0.05f, 0);
        if (transform.position.y < -5.0f)
        {
            Destroy(gameObject);
        }

        if (d < r1 + r2)
        {
            GameObject director = GameObject.Find("GameDirector");
            director.GetComponent<GameDirector>().DecreaseHp();
            Destroy(gameObject);
        }
        
    }
}
