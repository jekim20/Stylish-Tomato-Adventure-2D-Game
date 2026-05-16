using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ground8Controller : MonoBehaviour
{
    float speed = 0;
    Vector2 startPos;
    float minY = -3.0f;
    float maxY = 3.0f;

    void Start()
    {

    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            this.startPos = Input.mousePosition;
        }
        else if (Input.GetMouseButton(1))
        {
            Vector2 endPos = Input.mousePosition;
            float swipeLength = (endPos.y - this.startPos.y);

            this.speed = swipeLength / 500.0f;
        }

        float newYPos = transform.position.y + this.speed * Time.deltaTime;
        newYPos = Mathf.Clamp(newYPos, minY, maxY);
        transform.position = new Vector3(transform.position.x, newYPos, transform.position.z);

        this.speed *= 0.98f;
    }
}
