using UnityEngine;
public class BallBounceDust : MonoBehaviour
{
    [SerializeField] private ParticleSystem bounceDustPrefab;

    private void OnCollisionEnter(Collision collision)
    {

        if (bounceDustPrefab == null)
        {
            return;
        }

        ContactPoint contact = collision.GetContact(0);

        ParticleSystem dust = Instantiate(
            bounceDustPrefab,
            contact.point + contact.normal * 0.05f,
            Quaternion.identity
        );

        dust.gameObject.SetActive(true);
        dust.Play(true);
        Destroy(dust.gameObject, 2f);
    }
}