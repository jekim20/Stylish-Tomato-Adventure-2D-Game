using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ground3Controller : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float moveRangeYMin = -1.0f; 
    public float moveRangeYMax = 1.0f; 

    private Vector3 startPos;
    private Vector3 targetPosition;

    void Start()
    {
        startPos = transform.position;
        ChooseNewTargetPosition();
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            ChooseNewTargetPosition();
        }
    }

    private void ChooseNewTargetPosition()
    {
        float newY = Random.Range(moveRangeYMin, moveRangeYMax);
        targetPosition = new Vector3(startPos.x, newY, startPos.z);
    }
}
