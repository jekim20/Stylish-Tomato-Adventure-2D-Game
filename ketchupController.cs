using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ketchupController : MonoBehaviour
{
    float rotSpeed = -1f;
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

        transform.Rotate(Vector3.forward * rotSpeed * Time.deltaTime); 


        transform.Translate(0, -0.1f, 0);

        if (transform.position.y < -5.0f)
        {
            Destroy(gameObject);
        }


        Vector2 p1 = transform.position;
        Vector2 p2 = this.tomato.transform.position;
        Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 0.1f;
        float r2 = 1.0f;

        transform.Rotate(0, 0, this.rotSpeed);



        this.rotSpeed *= 0.95f;

        if (d < r1 + r2)
        {
            GameObject director = GameObject.Find("GameDirector");
            director.GetComponent<GameDirector>().IncreaseHp();
            Destroy(gameObject);
        }
    }
}
