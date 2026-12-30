using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance {get; private set;}
    [SerializeField] private AudioClip menuAndLevelSelectMusic;
    [SerializeField] private AudioClip gameplayLevelMusic;

    [SerializeField] private List<string>menuScenes = new List<string>{"Home MainMenu", "LevelsScene" , "GameEndScene"};
    [SerializeField] private string levelScenePrefix = "Level ";

    [Range(0f, 1f)] [SerializeField] private float volume = 0.6f;

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string musicExposedParam = "MusicVolume";

    private const string MusicVolumekey = "StepCarefully_MusicVolume";

    private AudioSource musicSource;
    private AudioClip currentTrack;

    public float CurrentVolume => musicSource != null ? musicSource.volume : volume;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        } 

        Instance = this;
        DontDestroyOnLoad(gameObject);

volume = GetSavedVolumeOrDefault(volume);

        musicSource = GetComponent<AudioSource>();

        if(musicSource == null) 
           musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f; 
       
       ApplyVolume(volume); 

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

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        PlayerPrefs.SetFloat(MusicVolumekey, volume);
        PlayerPrefs.Save();
        ApplyVolume(volume);

    }

    public float GetSavedVolumeOrDefault(float fallback = 0.6f)
    {
        return PlayerPrefs.HasKey(MusicVolumekey)  ? Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumekey)) : Mathf.Clamp01(fallback);
    }

    private void ApplyVolume(float value)
    {
        float clamped = Mathf.Clamp01(value);

        if(musicSource != null) 
          musicSource.volume = clamped;
        
        if(audioMixer != null && !string.IsNullOrWhiteSpace(musicExposedParam))
        {
            float db = clamped <= 0.0001f ? -80f : Mathf.Log10(clamped) * 20f;
            audioMixer.SetFloat(musicExposedParam, db);
        }
    }
    private void ApplyMusicForScene(string sceneName)
    {
        AudioClip targetTrack = GetTrackForScene(sceneName);

        if(targetTrack == null) return;

        if(currentTrack == targetTrack && musicSource.isPlaying) 
          return;

          currentTrack = targetTrack;
          musicSource.clip = targetTrack;
          ApplyVolume(volume);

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
