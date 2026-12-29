using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class InverseControls : MonoBehaviour
{
    [SerializeField] private bool forceInvert;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform flipTarget;

    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float shakeDuration = 0.12f;
    [SerializeField] private float shakeMagnitude = 0.06f;

    private int activeZoneCount;
    private float baseScaleX = 1f;
    private Coroutine shakeRoutine;

    public bool IsInverted => enabled && (forceInvert || activeZoneCount > 0);

    private void Awake()
    {
        if(spriteRenderer == null) 
           spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        if(flipTarget == null) 
        flipTarget = transform;

       baseScaleX = Mathf.Abs(flipTarget.localScale.x);
       if(baseScaleX < 0.0001f) baseScaleX = 1f;

        if(cameraTarget == null && Camera.main != null)   
           cameraTarget = Camera.main.transform;
        
     }

    private void OnDisable()
    {
        activeZoneCount = 0;
        forceInvert = false;
    }

    public void EnterInverseZone(float duration = -1f, float magnitude = -1f)
    {
        if(!enabled) return;
        activeZoneCount++;

        TriggerMicroShake( duration > 0f ? duration : shakeDuration, magnitude > 0f ? magnitude : shakeMagnitude); 
    }

    public void ExitInverseZone()
    {
        activeZoneCount = Mathf.Max(0, activeZoneCount - 1);
    }

    public float GetHorizontalInput()
    {
        float raw = Input.GetAxisRaw("Horizontal");
        if(!IsInverted) return raw;
        return -raw;
    }

    public void ApplyFacing(float moveDirection)
    {
        if(Mathf.Approximately(moveDirection, 0f)) return;

        bool faceRight = moveDirection > 0f;

        if(spriteRenderer != null)
        {
            spriteRenderer.flipX = faceRight;
        }
        else if(flipTarget != null)
        {
            Vector3 scale = flipTarget.localScale;
            scale.x = faceRight ? baseScaleX : -baseScaleX;
            flipTarget.localScale = scale;
        }
    }

    public void TriggerMicroShake(float duration, float magnitude)
    {
        if(cameraTarget == null) return;

        if(shakeRoutine != null)
           StopCoroutine(shakeRoutine);
        
        shakeRoutine = StartCoroutine(MicroShakeRoutine(duration, magnitude));
    }

    private IEnumerator MicroShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        Vector3 originalLocalPos = cameraTarget.localPosition;

        while(elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float damper = 1f - Mathf.Clamp01(elapsed / duration);
            float offsetX = Random.Range(-1f, 1f) * magnitude * damper;
            float offsetY = Random.Range(-1f, 1f) * magnitude * damper;

            cameraTarget.localPosition = originalLocalPos + new Vector3(offsetX, offsetY, 0f);

            yield return null;
        }

        cameraTarget.localPosition = originalLocalPos;
        shakeRoutine = null;
    }
}
