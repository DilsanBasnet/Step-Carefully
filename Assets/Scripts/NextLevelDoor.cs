using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelDoor : MonoBehaviour
{
   [SerializeField] private string playerTag = "Player";
   [SerializeField] private Animator animator;
   [SerializeField] private string closeTriggerName = "Close";
    [SerializeField] private float loadDelay = 0.4f;
   [SerializeField] private bool useNextBuildIndex = true;
   [SerializeField] private string nextSceneName = "";

   private bool triggered;

    private void Awake()
    {
        if(animator == null) 
         animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(triggered || !IsPlayer(other.gameObject)) return;
        triggered = true;
        StartCoroutine(CloseAndLoad()); 
    }

    private IEnumerator CloseAndLoad()
    {
        if (animator != null && !string.IsNullOrEmpty(closeTriggerName))
          animator.SetTrigger(closeTriggerName);

        if(loadDelay > 0f) 
          yield return new WaitForSeconds(loadDelay);
        
        if(useNextBuildIndex)
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings) 
              SceneManager.LoadScene(nextIndex);
        }
        else if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private bool IsPlayer(GameObject obj)
    {
        if(obj.CompareTag(playerTag)) return true;
        Transform current = obj.transform.parent;

        while(current != null)
        {
            if(current.CompareTag(playerTag)) return true;
           current = current.parent;
        }
        return false;
    }
}
