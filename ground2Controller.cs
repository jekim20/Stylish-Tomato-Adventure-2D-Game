using UnityEngine;

public class ground2Controller : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float moveRangeYMin = -2.0f; 
    public float moveRangeYMax = 2.0f; 

    private Vector3 startPos;
    private Vector3 targetPosition;

    private void Start()
    {
        startPos = transform.position;
        ChooseNewTargetPosition();
    }

    private void FixedUpdate()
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
