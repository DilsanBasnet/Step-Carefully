using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
   public float shakeTime = 0.12f;
   public float Power = 0.2f;

   public CinemachineImpulseSource impulseSource;

    void Start()
    {
       if(impulseSource == null) 
       impulseSource = GetComponent<CinemachineImpulseSource>();

    }

    public void Shake()
    {
        if(impulseSource == null) return;
        impulseSource.GenerateImpulseWithForce(Power);
    }

}
