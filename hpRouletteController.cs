using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hpRouletteController : MonoBehaviour
{
    float rotSpeed = 0;
    bool isPressed = false;
    string[] luck = { "+0.1", "-0.1" };

    void Start()
    {
    }

    void Update()
    {
        if (Input.GetMouseButton(2))
        {
            isPressed = true;
            this.rotSpeed = -10;
        }

        if (Input.GetMouseButtonUp(2))
        {
            isPressed = false;
            this.rotSpeed = 0;

            if (this.rotSpeed == 0f)
            {
                int selectedluck = (int)Mathf.Round(transform.rotation.eulerAngles.z / 60f) % luck.Length;
                Debug.Log(luck[selectedluck]);

                if (luck[selectedluck] == "+0.1")
                {
                    GameObject director = GameObject.Find("GameDirector");
                    director.GetComponent<GameDirector>().IncreaseHp();
                }
                else
                {
                    GameObject director = GameObject.Find("GameDirector");
                    director.GetComponent<GameDirector>().DecreaseHp();
                }
            }
        }

        transform.Rotate(0, 0, this.rotSpeed);
               
    }
}
