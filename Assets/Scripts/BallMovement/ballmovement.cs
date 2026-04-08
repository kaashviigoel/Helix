using System.Runtime.CompilerServices;
using UnityEngine;

public class ballmovement : MonoBehaviour
{

    private bool ignoreNextCollision;
    public Rigidbody rb;
    public float impulseForce=6f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (ignoreNextCollision)
            return;
        Debug.Log("Ball is collided");
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(Vector3.up*impulseForce, ForceMode.Impulse);

        ignoreNextCollision = true;
        Invoke("AllowCollision", .2f);

        
    }


    private void AllowCollision()
    {
        ignoreNextCollision = false;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
