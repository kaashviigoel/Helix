using System.Runtime.CompilerServices;
using UnityEngine;

public class ballmovement : MonoBehaviour
{

    private bool ignoreNextCollision;
    public Rigidbody rb;
    public float impulseForce=5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (ignoreNextCollision)
            return;

        // Check tags
        if (collision.gameObject.CompareTag("Safe"))
        {
            Debug.Log("SAFE");
        }
        else if (collision.gameObject.CompareTag("Death"))
        {
            Debug.Log("UNSAFE");
            if (DeathScreen.Instance != null)
            {
                DeathScreen.Instance.GameOver();
            }
            return;
        }
        

        rb.linearVelocity = Vector3.zero;
        rb.AddForce(Vector3.up * impulseForce, ForceMode.Impulse);

        ignoreNextCollision = true;
        Invoke("AllowCollision", 0.2f);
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
