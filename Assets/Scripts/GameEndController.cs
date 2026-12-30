using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameEndController : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "Home MainMenu";
    [SerializeField] private AudioClip buttonClickSfx;
    [SerializeField] private float clickActionDelay = 0.15f;

    [SerializeField] private Button returnButton;
    [SerializeField] private Button exitButton;

    private AudioSource audioSource;
    private bool isBusy;

    private void Awake()
    {
        Debug.Log("GameEndController Awake");
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null) 
          audioSource = gameObject.AddComponent<AudioSource>();
        
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        Time.timeScale = 1f;

        if(returnButton != null)
        {
            returnButton.onClick.RemoveListener(ReturnToMainMenu);
            returnButton.onClick.AddListener(ReturnToMainMenu);
        }
        if(exitButton != null)
        {
            exitButton.onClick.RemoveListener(ExitGame);
            exitButton.onClick.AddListener(ExitGame);
        }
    }

    public void ReturnToMainMenu()
    {
        if(isBusy || string.IsNullOrWhiteSpace(mainMenuSceneName)) return;
        StartCoroutine(PlaySfxAndLoadMenu());
    }

    public void ExitGame()
    {
        if (isBusy) return;
        StartCoroutine(PlaySfxAndQuit());
    }

    private IEnumerator PlaySfxAndLoadMenu()
    {
        isBusy = true;
        PlayClickSound();

        if(buttonClickSfx != null && clickActionDelay > 0f) 
         yield return new WaitForSecondsRealtime(clickActionDelay);
        
        if(Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            isBusy = false;
        }
    }

    private IEnumerator PlaySfxAndQuit()
    {
        isBusy = true;
        PlayClickSound();

        if(buttonClickSfx != null && clickActionDelay > 0f) 
          yield return new WaitForSecondsRealtime(clickActionDelay);

    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
       Application.Quit();
    #endif 
    }
    private void PlayClickSound()
    {
        if(buttonClickSfx != null && audioSource != null) 
          audioSource.PlayOneShot(buttonClickSfx);
    }
}
