using UnityEngine;

public class InverseControlZone : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float shakeDuration = 0.12f;
    [SerializeField] private float shakeMagnitude = 0.06f;
    [SerializeField] private bool shakeOnExit = false;

    private void Reset()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>(); 
        box.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        InverseControls controls = FindPlayerInverseControls(other);
        if(controls == null) return;

        controls.EnterInverseZone(shakeDuration, shakeMagnitude);
    }

    private void OnTriggerExit2D(Collider2D other) 
    {
        InverseControls controls = FindPlayerInverseControls(other);
        if(controls == null) return;

        controls.ExitInverseZone();

        if(shakeOnExit) 
          controls.TriggerMicroShake(shakeDuration * 0.7f, shakeMagnitude * 0.6f);
        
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
