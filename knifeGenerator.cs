using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class knifeGenerator : MonoBehaviour
{
    public GameObject knifePrefab;
    float span = 3.0f;
    float delta = 0;

   
    void Update()
    {
        this.delta += Time.deltaTime;
        if(this.delta > this.span)
        {
            this.delta = 0;
            GameObject go = Instantiate(knifePrefab) as GameObject;
            int px = Random.Range(-10, 10);
            go.transform.position = new Vector3(px, 7, 0);
        }
    }
}
