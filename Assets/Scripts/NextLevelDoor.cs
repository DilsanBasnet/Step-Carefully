using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelDoor : MonoBehaviour
{
   [SerializeField] private string playerTag = "Player";
   [SerializeField] private Animator animator;
   [SerializeField] private string closeTriggerName = "Close";
   [SerializeField] private AudioClip doorSound;
    [SerializeField] private float loadDelay = 0.75f;
   [SerializeField] private bool useNextBuildIndex = true;
   [SerializeField] private string nextSceneName = "";

   [SerializeField] private int currentLevelNumber = 1;
   [SerializeField] private bool unlockNextLevelOnExit = true;

   [SerializeField] private int finalLevelNumber = 20;
   [SerializeField] private string gameEndSceneName = "GameEndScene";

   private bool triggered;
   private AudioSource audioSource;

    private void Awake()
    {
        if(animator == null) 
         animator = GetComponent<Animator>();
        
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null) 
           audioSource = gameObject.AddComponent<AudioSource>();
        
        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(triggered || !IsPlayer(other.gameObject)) return;
        triggered = true;
        StartCoroutine(CloseAndLoad()); 
    }

    private IEnumerator CloseAndLoad()
    {
        if(doorSound != null && audioSource != null)
           audioSource.PlayOneShot(doorSound);
           
        if (animator != null && !string.IsNullOrEmpty(closeTriggerName))
          animator.SetTrigger(closeTriggerName);

        if(loadDelay > 0f) 
          yield return new WaitForSeconds(loadDelay);

          bool isFinalLevel = currentLevelNumber >= finalLevelNumber;

          if(unlockNextLevelOnExit && !isFinalLevel) 
            LevelSelectController.UnlockLevel(currentLevelNumber + 1);

            if(isFinalLevel && !string.IsNullOrWhiteSpace(gameEndSceneName))
        {
            SceneManager.LoadScene(gameEndSceneName);
            yield break;
        }

        
        if(useNextBuildIndex)
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings) 
              SceneManager.LoadScene(nextIndex);
            else if (!string.IsNullOrWhiteSpace(gameEndSceneName))
              SceneManager.LoadScene(gameEndSceneName);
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
