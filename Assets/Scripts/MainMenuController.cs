using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
  [SerializeField] private string level1SceneName = "Level 1";
  [SerializeField] private string levelsSceneName = "LevelsScene";
  [SerializeField] private AudioClip buttonClickSfx;
  [SerializeField] private float clickLoadDelay = 0.15f;
  private AudioSource audioSource;
  private bool isLoadingScene;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if(audioSource == null) 
           audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    public void PlayGame()
    {
        LoadSceneWithSfx(level1SceneName);
    }

    public void OpenLevelsScene()
    {
        LoadSceneWithSfx(levelsSceneName);
    }

    public void PlayClickSound()
    {
        if(buttonClickSfx != null && audioSource != null)  
           audioSource.PlayOneShot(buttonClickSfx);
    }

    private void LoadSceneWithSfx(string sceneName)
    {
        if(isLoadingScene || string.IsNullOrWhiteSpace(sceneName))
          return;

        isLoadingScene = true;
        StartCoroutine(PlaySfxAndLoadRoutine(sceneName));
    }

    private IEnumerator PlaySfxAndLoadRoutine(string sceneName)
    {
        PlayClickSound();
        
        float delay = buttonClickSfx != null ? Mathf.Max(0f, clickLoadDelay) : 0f;

        if(delay > 0f)
           yield return new WaitForSeconds(delay);
        
        SceneManager.LoadScene(sceneName);
    }
}
