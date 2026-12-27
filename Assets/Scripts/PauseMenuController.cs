using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private KeyCode toggleKey = KeyCode.Q;
    [SerializeField] private string mainMenuSceneName = "Home MainMenu";
    [SerializeField] private AudioClip buttonClickSfx;
    [SerializeField] private float clickActionDelay = 0.15f;

    private AudioSource audioSource;
    private bool isPaused;
    private bool isBusy;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if(audioSource == null) 
           audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        if(pausePanel != null) 
           pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if(isBusy) return;

        if(Input.GetKeyDown(toggleKey))
        {
            if(isPaused) 
              ResumeGame();
            else
              PauseGame();
        }
    }

    public void PauseGame()
    {
        if(isBusy || isPaused) return;
        PlayClickSound();
        isPaused = true;

        if(pausePanel != null) 
           pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if(isBusy || !isPaused)  return;

        PlayClickSound();
        isPaused = false;
        Time.timeScale = 1f;

        if(pausePanel != null) 
           pausePanel.SetActive(false);
    }

    public void RestartLevel()
    {
        if(isBusy) return;
        StartCoroutine(PlaySfxAndReloadRoutine());
    }

    public void ReturnToMainMenu()
    {
        if(isBusy || string.IsNullOrWhiteSpace(mainMenuSceneName)) return;
        StartCoroutine(PlaySfxAndLoadMenuRoutine());
    }

    private IEnumerator PlaySfxAndReloadRoutine()
    {
        isBusy = true;
        PlayClickSound();

        Time.timeScale = 1f;

        float delay = buttonClickSfx != null ? Mathf.Max(0f, clickActionDelay) : 0f;
        if(delay > 0f) 
           yield return new WaitForSecondsRealtime(delay);

        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }

    private IEnumerator PlaySfxAndLoadMenuRoutine() 
    {
        isBusy = true;
        PlayClickSound();

        Time.timeScale = 1f;
        float delay = buttonClickSfx != null ? Mathf.Max(0f, clickActionDelay) : 0f;
        if(delay > 0f) 
           yield return new WaitForSecondsRealtime(delay);
        
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void PlayClickSound()
    {
        if(buttonClickSfx != null && audioSource != null) 
           audioSource.PlayOneShot(buttonClickSfx);
    }

    private void OnDestroy()
    {
        if(Time.timeScale == 0f)
        Time.timeScale = 1f;
    }
}
