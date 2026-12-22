using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerDeath death = other.GetComponentInParent<PlayerDeath>();

        if(death != null)
        {
            death.Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerDeath death = collision.collider.GetComponentInParent<PlayerDeath>();

        if(death != null)
        {
            death.Die();
        }
    }
}
