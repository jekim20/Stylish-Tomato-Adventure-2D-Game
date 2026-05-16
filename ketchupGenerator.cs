using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ketchupGenerator : MonoBehaviour
{
    public GameObject ketchupPrefab;
    float span = 4.0f;
    float delta = 0;

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            GameObject go = Instantiate(ketchupPrefab) as GameObject;
            int px = Random.Range(0, 5);
            go.transform.position = new Vector3(px, 4, 0);
        }
    }
}
