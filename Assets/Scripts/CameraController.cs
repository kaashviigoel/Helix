using System;
using JetBrains.Annotations;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody playerRb;
    public Vector3 offset;

    void Update()
    {
        Vector3 pos = transform.position;

        // Move camera only when player is falling
        if (playerRb.linearVelocity.y < -0.1f)   // threshold to ignore tiny bounces
        {
            float targetY = playerRb.position.y + offset.y;

            if (targetY < pos.y)
            {
                pos.y = targetY;
            }
        }

        transform.position = pos;
       
    }
}
