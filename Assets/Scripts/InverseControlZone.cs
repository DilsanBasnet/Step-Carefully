using UnityEngine;

public class InverseControlZone : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float shakeDuration = 0.18f;
    [SerializeField] private float shakeMagnitude = 0.14f;
    [SerializeField] private bool shakeOnExit = true;
    [SerializeField] private AudioClip triggerSfx;
    [SerializeField] private bool playSfxOnExit = false;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null) 
           audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }
 private void Reset()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>(); 
        box.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        InverseControls controls = FindPlayerInverseControls(other);
        if(controls == null) return;

        PlayTriggerSfx();
        controls.EnterInverseZone(shakeDuration, shakeMagnitude);
    }

    private void OnTriggerExit2D(Collider2D other) 
    {
        InverseControls controls = FindPlayerInverseControls(other);
        if(controls == null) return;

        controls.ExitInverseZone();

        if(playSfxOnExit)
           PlayTriggerSfx();

        if(shakeOnExit) 
          controls.TriggerMicroShake(shakeDuration * 0.75f, shakeMagnitude * 0.6f);
        
    }

private void PlayTriggerSfx()
    {
        if(triggerSfx != null && audioSource != null) 
        audioSource.PlayOneShot(triggerSfx, sfxVolume);
    }
    private InverseControls FindPlayerInverseControls(Collider2D other)
    {
        if(other.CompareTag(playerTag)) 
           return other.GetComponent<InverseControls>();
        

        InverseControls inParent = other.GetComponentInParent<InverseControls>();
        if(inParent != null && inParent.CompareTag(playerTag)) 
         return inParent;

        return null;
    }
}
