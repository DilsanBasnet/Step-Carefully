using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectController : MonoBehaviour
{
   public const string UnlockedLevelKey = "StepCarefully_UnlockedLevel";

   [SerializeField] private GameObject levelPanel1;
   [SerializeField] private GameObject levelPanel2;

   [SerializeField] private List<Button> levelButtons = new List<Button>();
   [SerializeField] private string sceneNamePrefix = "Level";
   [SerializeField] private int startingLevelNumber = 1;

   [SerializeField] private string mainMenuSceneName = "Home MainMenu";

   [SerializeField] private Color unlockedColor = Color.white;
   [SerializeField] private Color lockedColor = new Color(0.45f, 0.45f, 0.45f, 0.75f);
   [SerializeField] private List<GameObject> lockIcons = new List<GameObject>();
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

        if(!PlayerPrefs.HasKey(UnlockedLevelKey))
           PlayerPrefs.SetInt(UnlockedLevelKey, 1) ;
        
        ShowPanel1();
        RefreshLevelButtons();
    }

    public void ShowPanel1()
    {
        PlayClickSound();

        if(levelPanel1 != null) levelPanel1.SetActive(true);
        if(levelPanel2 != null) levelPanel2.SetActive(false);
    }

    public void ShowPanel2()
    {
        PlayClickSound();
        if(levelPanel1 != null) levelPanel1.SetActive(false);
        if(levelPanel2 != null) levelPanel2.SetActive(true);
    }

    public void BackToMainMenu()
    {
        if(isLoadingScene || string.IsNullOrWhiteSpace(mainMenuSceneName)) return;

        isLoadingScene = true;
        StartCoroutine(PlaySfxAndLoadScene(mainMenuSceneName));
    }
    public void RefreshLevelButtons()
    {
        int highestUnlocked = PlayerPrefs.GetInt(UnlockedLevelKey, 1);

        for (int i = 0; i < levelButtons.Count; i++)
        {
            Button btn = levelButtons[i];
            
            if(btn == null) continue;

            int levelNumber = startingLevelNumber + i;
            bool isUnlocked = levelNumber <= highestUnlocked;

            btn.interactable = isUnlocked;

            if(btn.targetGraphic != null)
               btn.targetGraphic.color = isUnlocked ? unlockedColor : lockedColor;

            if(i < lockIcons.Count && lockIcons[i] != null) 
               lockIcons[i].SetActive(!isUnlocked);

            btn.onClick.RemoveAllListeners();
            int capturedLevel = levelNumber;
            btn.onClick.AddListener(() => OnLevelButtonClicked(capturedLevel));
        }
    }

    private  void OnLevelButtonClicked(int levelNumber)
    {
        if(isLoadingScene) return;

        int highestUnlocked = PlayerPrefs.GetInt(UnlockedLevelKey, 1);

        if(levelNumber > highestUnlocked) return;

        isLoadingScene = true;
        StartCoroutine(PlaySfxAndloadLevel(levelNumber));
    }

    private IEnumerator PlaySfxAndloadLevel(int levelNumber)
    {
        PlayClickSound();
        float delay = buttonClickSfx != null ? Mathf.Max(0f, clickLoadDelay) : 0f;

        if(delay > 0f) 
           yield return new WaitForSeconds(delay);

        string prefix = string.IsNullOrWhiteSpace(sceneNamePrefix) ? "Level" : sceneNamePrefix.Trim();
        SceneManager.LoadScene($"{prefix} {levelNumber}");
    }

    private IEnumerator PlaySfxAndLoadScene(string sceneName)
    {
        PlayClickSound();
        float delay = buttonClickSfx != null ? Mathf.Max(0f, clickLoadDelay) : 0f;

        if(delay > 0f) 
           yield return new WaitForSeconds(delay);
        
        SceneManager.LoadScene(sceneName);
           
    }

    public void PlayClickSound()
    {
        if(buttonClickSfx != null && audioSource != null) 
           audioSource.PlayOneShot(buttonClickSfx);
    }

    public static void UnlockLevel(int levelNumber)
    {
        int current = PlayerPrefs.GetInt(UnlockedLevelKey, 1);
        if(levelNumber > current)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, levelNumber);
            PlayerPrefs.Save();
        }
    }
} 
