using UnityEngine;

public class Jumping : MonoBehaviour
{
    [SerializeField] private float jumpForce = 9.4f;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private bool resetVerticalVelocity = true;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null) 
           audioSource = gameObject.AddComponent<AudioSource>();
        
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
           ApplySpringForce(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
           ApplySpringForce(collision.gameObject);
    } 
    private void ApplySpringForce(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if(rb == null) return;

        if(resetVerticalVelocity) 
          rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if(audioClip != null && audioSource != null) 
          audioSource.PlayOneShot(audioClip);
    }
}
