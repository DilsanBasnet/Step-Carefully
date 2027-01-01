using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class TouchHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private UnityEvent onPress;
    [SerializeField] private UnityEvent onRelease;

    private bool isPressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        if(isPressed) return;
        isPressed = true;
        onPress?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData) => Release();
    public void OnPointerExit(PointerEventData eventData) => Release();

 private void OnDisable() => Release();

 private void Release()
    {
        if(!isPressed) return;
        isPressed = false;
        onRelease?.Invoke();
    }
}
