using UnityEngine;

public class InverseControlZone : MonoBehaviour
{
    public enum OneShotBehavior
    {
        InvertCurrentState, StayInverted
    }

    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float shakeDuration = 0.18f;
    [SerializeField] private float shakeMagnitude = 0.14f;
    [SerializeField] private bool shakeOnExit = true;
    [SerializeField] private AudioClip triggerSfx;
    [SerializeField] private bool playSfxOnExit = false;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;

    [SerializeField] private bool destroyOnTrigger = true;
    [SerializeField] private OneShotBehavior oneShotBehavior = OneShotBehavior.InvertCurrentState;
    [SerializeField] private float destroyDelay = 0.05f;
    private AudioSource audioSource;
    private bool hasTriggered;
    private Collider2D zoneCollider;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null) 
           audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        zoneCollider = GetComponent<Collider2D>();
    }
 private void Reset()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>(); 
        box.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
      if(hasTriggered) return;

      InverseControls controls = FindPlayerInverseControls(other);
      if(controls == null) return;

      hasTriggered = true;
      PlayTriggerSfx();

      if(destroyOnTrigger)
        {
            if(oneShotBehavior == OneShotBehavior.StayInverted) 
               controls.SetForceInvert(true);
            else 
               controls.ToggleForceInvert();
            
            controls.TriggerMicroShake(shakeDuration, shakeMagnitude);

            if(zoneCollider != null) 
               zoneCollider.enabled = false;
            
            Destroy(gameObject, Mathf.Max(0f, destroyDelay));
            return;
        }
        controls.EnterInverseZone(shakeDuration, shakeMagnitude);
    }

    private void OnTriggerExit2D(Collider2D other) 
    {
       if(destroyOnTrigger && hasTriggered) return;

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
