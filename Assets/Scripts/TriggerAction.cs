using UnityEngine;

public class TriggerAction : MonoBehaviour
{
    public enum ActionType { Move, Toggle, Scale} 
    public enum ToggleMode
    {
        Set, Flip
    }

    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool checkParents = true;

    [SerializeField] private AudioClip sound;
    [SerializeField] private float delay = 0f;
    [SerializeField] private bool resetOnExit = false;

    [SerializeField] private ActionType action = ActionType.Move;
}
