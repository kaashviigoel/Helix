using UnityEngine;

public class BallBouncing : MonoBehaviour
{
    public float bounceHeight = 0.5f;
    public float bounceSpeed = 3f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float yOffset = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed)) * bounceHeight;

        transform.position = new Vector3(
            startPos.x,
            startPos.y + yOffset,
            startPos.z
        );
    }
}