using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class InverseControls : MonoBehaviour
{
    [SerializeField] private bool forceInvert;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform flipTarget;

    [SerializeField] private float inputSmoothTime = 0.04f;

    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float shakeDuration = 0.18f;
    [SerializeField] private float shakeMagnitude = 0.14f;

    private int activeZoneCount;
    private float baseScaleX = 1f;
    private float smoothedInput;
    private float inputVelocity;
    private Vector3 appliedShakeOffset;
    private Coroutine shakeRoutine;

    private bool touchLeftHeld;
    private bool touchRightHeld;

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
        smoothedInput = 0f;
        inputVelocity = 0f;
        touchLeftHeld = false;
        touchRightHeld = false;
        ClearShakeOffset();
        
    }

    private void LateUpdate()
    {
        ClearShakeOffset();
    }

    public void SetTouchLeft(bool held) => touchLeftHeld = held;
    public void SetTouchRight(bool held) => touchRightHeld = held;

    public void SetForceInvert(bool inverted)
    {
        if(!enabled) return;
        forceInvert = inverted;
    }

    public void ToggleForceInvert()
    {
        if(!enabled) return;
        forceInvert = !forceInvert;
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

        float touchAxis = (touchRightHeld ? 1f : 0f) - (touchLeftHeld ? 1f : 0f);
        if(Mathf.Abs(touchAxis) > 0.01)
          raw = touchAxis;

        float target = IsInverted ? - raw : raw;

        if(inputSmoothTime > 0f)
        {
            smoothedInput = Mathf.SmoothDamp(smoothedInput, target, ref inputVelocity, inputSmoothTime);

            if(Mathf.Abs(target) < 0.01f && Mathf.Abs(smoothedInput) < 0.02f)
            {
                smoothedInput = 0f;
                inputVelocity = 0f;
            }
            return smoothedInput;
        }

        return target;
    }

    public void ApplyFacing(float moveDirection)
    {
        if(Mathf.Abs(moveDirection) < 0.05f) return;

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

        while(elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float damper = 1f - Mathf.Clamp01(elapsed / duration);
            float offsetX = Random.Range(-1f, 1f) * magnitude * damper;
            float offsetY = Random.Range(-1f, 1f) * magnitude * damper;

            ClearShakeOffset();
            appliedShakeOffset = new Vector3(offsetX, offsetY, 0f);
            cameraTarget.localPosition += appliedShakeOffset;

            yield return null;
        }

        ClearShakeOffset();
        shakeRoutine = null;
    }

private void ClearShakeOffset()
    {
        if(cameraTarget != null && appliedShakeOffset != Vector3.zero)
        {
            cameraTarget.localPosition -= appliedShakeOffset;
            appliedShakeOffset = Vector3.zero;
        }
    }
}
