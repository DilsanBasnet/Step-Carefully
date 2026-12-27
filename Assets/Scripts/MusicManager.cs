using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance {get; private set;}
    [SerializeField] private AudioClip menuAndLevelSelectMusic;
    [SerializeField] private AudioClip gameplayLevelMusic;

    [SerializeField] private List<string>menuScenes = new List<string>{"Home MainMenu", "LevelsScene"};
    [SerializeField] private string levelScenePrefix = "Level ";

    [Range(0f, 1f)] [SerializeField] private float volume = 0.6f;

    private AudioSource musicSource;
    private AudioClip currentTrack;

    private void Awake()
    {
        if(Instance !=  null && Instance != this)
        {
            Destroy(gameObject);
            return;
        } 

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = GetComponent<AudioSource>();

        if(musicSource == null) 
           musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f; 
        musicSource.volume = volume;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

    }
    private void Start()
    {
        ApplyMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyMusicForScene(scene.name);
    }

    private void ApplyMusicForScene(string sceneName)
    {
        AudioClip targetTrack = GetTrackForScene(sceneName);

        if(targetTrack == null) return;

        if(currentTrack == targetTrack && musicSource.isPlaying) 
          return;

          currentTrack = targetTrack;
          musicSource.clip = targetTrack;
          musicSource.volume = volume;
          musicSource.Play();
    }

    private AudioClip GetTrackForScene(string sceneName)
    {
        if(menuScenes.Contains(sceneName))
           return menuAndLevelSelectMusic;

        if(!string.IsNullOrWhiteSpace(sceneName) && sceneName.StartsWith(levelScenePrefix))
          return gameplayLevelMusic;

        return menuAndLevelSelectMusic;
    }
}
