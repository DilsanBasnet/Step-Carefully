using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
   public float shakeTime = 0.12f;
   public float Power = 0.2f;

   private Vector3 startPos;
   private Coroutine shakeRoutine;

    void Start()
    {
        startPos = transform.localPosition;


    }

    public void Shake()
    {
        if(shakeRoutine != null) 
          StopCoroutine(shakeRoutine);

          shakeRoutine = StartCoroutine(ShakeNow());
    }
    IEnumerator ShakeNow()
    {
        float timer = 0f;
        while(timer < shakeTime)
        {
            Vector2 offset = Random.insideUnitCircle * Power;
            transform.localPosition = startPos + new Vector3(offset.x, offset.y, 0f) ;
            timer += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = startPos;
        shakeRoutine = null;
    }
}
