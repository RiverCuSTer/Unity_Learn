using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float waitTime = 1f;
    float waitedTime = 0f;
    Vector3 startPosition;
    Vector3 endPosition;
    bool movingTo = true;
    bool waiting = false;

    void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + Vector3.right * 6f;
    }

    void Update()
    {
        Vector3 target;

        if (waiting == true)
        {
            waitedTime += Time.deltaTime;

            if (waitedTime >= waitTime)
            {
                waiting = false;
                waitedTime = 0f;
                movingTo = !movingTo;
            }
        }
        else
        {
            target = startPosition;

        }

        if (movingTo == true)
        {
            target = endPosition;
        }
        else
        {
            target = startPosition;
        }

        float progress = Mathf.Clamp01(
            Vector3.Distance(startPosition, transform.position) / Vector3.Distance(startPosition, endPosition)
        );
        float speedFactor = 0.25f + 0.75f * Mathf.Abs(2f * progress - 1f);
        float currentSpeed = moveSpeed * speedFactor;

        transform.position = Vector3.MoveTowards(
            transform.position, target, currentSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            waiting = true;
        }
    }
}
