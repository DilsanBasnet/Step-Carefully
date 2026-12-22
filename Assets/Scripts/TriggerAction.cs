using System.Collections;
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

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = Vector3.zero;
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool localSpace = false;
    [SerializeField] private bool moveOnce = true;
    [SerializeField] private bool loop = false;
    [SerializeField] private bool loopForeverAfterTouch = true;

    [SerializeField] private GameObject toggleTarget;
    [SerializeField] private ToggleMode toggleMode = ToggleMode.Set;
    [SerializeField] private bool activeState = true;

    [SerializeField] private Vector3 addScale = Vector3.one;
    [SerializeField] private float scaleSpeed = 3f;
    [SerializeField] private bool scaleOnce = true;

    private AudioSource audioSource;
    private Vector3 startPos;
    private Vector3 startScale;
    private Vector3 worldOffset;
    private Vector3 posA;
    private Vector3 posB;
    private Vector3 nextPos;
    private Vector3 nextScale;

    private bool goingToA = true;
    private bool foreverActive;
    private bool moving;
    private bool movedOnce;
    private bool scaling;
    private bool scaledOnce;
    private bool soundPlayed;

    private Coroutine delayRoutine;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if(audioSource == null) 
        audioSource = gameObject.AddComponent<AudioSource>();

        if(toggleTarget == null) 
        toggleTarget = gameObject;

        if(target == null) 
        target = toggleTarget != null ? toggleTarget.transform : transform;

        startPos = target.position;
        startScale = target.localScale;
        RebuildMovePoints();
    }

    private void Update()
    {
        if(target == null) return;

        if(action == ActionType.Move && moving)
        {
            target.position = Vector3.MoveTowards(target.position, nextPos, speed * Time.deltaTime);

            if((target.position - nextPos).sqrMagnitude <= 0.0001f)
            {
                target.position = nextPos;

                if(loop || foreverActive)
                {
                    nextPos = goingToA ? posB : posA;
                    goingToA = !goingToA;
                    moving = true;
                    return;
                }

                moving = false;
                if(moveOnce) movedOnce = true;
            }
        }

        else if(action == ActionType.Scale && scaling)
        {
            target.localScale = Vector3.MoveTowards(target.localScale, nextScale, scaleSpeed * Time.deltaTime);

            if((target.localScale - nextScale).sqrMagnitude <= 0.0001f)
            {
                target.localScale = nextScale;
                scaling = false;

                if(scaleOnce) scaleOnce = true;

            }
        }
    }
    private void OnTriggerEnter(Collider other) => OnTouch(other.gameObject, playSound: false);
    private void OnCollisionEnter(Collision collision) => OnTouch(collision.gameObject, playSound: false);
    private void OnCollisionEnter2D(Collision2D collision) => OnTouch(collision.collider.gameObject, playSound: false);

    private void OnTriggerEnter2D(Collider2D other)
    {
        OnTouch(other.gameObject, playSound: true);
    }

    private void OnTriggerExit(Collider other) => TryReset(other.gameObject);
    private void OnTriggerExit2D(Collider2D other) => TryReset(other.gameObject);

    private void OnTouch(GameObject hitObj, bool playSound)
    {
        if(!IsPlayer(hitObj)) return;

        if(playSound && !soundPlayed && sound != null)
        {
            audioSource.PlayOneShot(sound);
            soundPlayed = true;
        }

        if(delay > 0f)
        {
            if(delayRoutine == null) 
            delayRoutine = StartCoroutine(RunDelayed());
        }
        else
        {
             RunAction();
        }
    }
    private IEnumerator RunDelayed()
    {
        yield return new WaitForSeconds(delay);
        RunAction(); 
        delayRoutine = null;
    }
    private void RunAction()
    {
        if(action == ActionType.Move)
        {
            if(target == null) return;
            RebuildMovePoints(); 

            if(loopForeverAfterTouch)
            {
                foreverActive = true;
                goingToA = true;
                nextPos = posA;
                moving = true;

                return;
            }
            if(loop)
            {
                goingToA = true;
                nextPos = posA;
                moving = true;
                return;
            }

            if(moveOnce && movedOnce) return;
            nextPos = posA;
            moving = true;
        }
        else if (action == ActionType.Scale)
        {
            if(target == null || (scaleOnce && scaledOnce)) return;
            nextScale = startScale + addScale;
            scaling = true;
        }

        else if(action == ActionType.Toggle && toggleTarget != null)
        {
            if(toggleMode == ToggleMode.Flip) 
            toggleTarget.SetActive(!toggleTarget.activeSelf);
            else 
            toggleTarget.SetActive(activeState);
        }
    }
private void TryReset(GameObject exitObj)
    {
        if(!resetOnExit) return;
        if(loopForeverAfterTouch && foreverActive) return;
        if(!IsPlayer(exitObj)) return;

        if(delayRoutine != null)
        {
            StopCoroutine(delayRoutine);
            delayRoutine = null;
        }

        if(action == ActionType.Move)
        {
            if(target != null) target.position = startPos;
            nextPos = posA;
            goingToA = true;
            foreverActive = false;
            moving = false;
        }

        else if(action == ActionType.Scale)
        {
            if(target != null) target.localScale = startScale;
            scaling = false;
            scaledOnce = false;
        }
    }

    private void RebuildMovePoints()
    {
        worldOffset = localSpace ? target.TransformVector(offset) : offset;
        posA = startPos + worldOffset;
        posB = startPos - worldOffset;
        nextPos = posA;
    }

    private bool IsPlayer(GameObject obj)
    {
        if(obj == null) return false;
        if(obj.CompareTag(playerTag)) return true;
        if(!checkParents) return false;

        Transform current = obj.transform.parent;
        
        while (current != null)
        {
            if(current.CompareTag(playerTag)) return true;
            current = current.parent;
        }
         return false;
    }
}
