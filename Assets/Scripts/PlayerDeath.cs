using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerDeath : MonoBehaviour
{
   public Transform spawnPoint;
   public float respawnDelay = 0.25f;
   public bool reloadScene = false;

   public CameraShake cameraShake;
   public SpriteRenderer sprite;

   public AudioClip deathSfx;

   private Rigidbody2D rb;
   private Player playerMovement;

   private AudioSource audioSource;
   private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<Player>();

        audioSource = GetComponent<AudioSource>();
        if(audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if(cameraShake == null && Camera.main != null) 
           cameraShake = Camera.main.GetComponent<CameraShake>();

        if(sprite == null)
            sprite = GetComponentInChildren<SpriteRenderer>();

        if(spawnPoint == null)
            {
                GameObject startObj = new GameObject("SpawnPoint");
                startObj.transform.position = transform.position;
                spawnPoint = startObj.transform;
            }
        }

        public void Die()
    {
        if(isDead) return;
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        isDead = true;

        if(deathSfx != null && audioSource != null) 
           audioSource.PlayOneShot(deathSfx);

        if(cameraShake != null)
            cameraShake.Shake();
        
        if(playerMovement != null) 
           playerMovement.enabled = false;

           if(rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if(sprite != null)
          sprite.enabled = false;

          yield return new WaitForSeconds(respawnDelay);

          if(reloadScene)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        transform.position = spawnPoint.position;

        if(rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;

        }
        if(sprite != null) 
           sprite.enabled = true;
        
        if(playerMovement != null) 
           playerMovement.enabled = true;

        isDead = false;  
    }

}
