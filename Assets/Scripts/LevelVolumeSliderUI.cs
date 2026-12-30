using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelVolumeSliderUI : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text percentText;
    private const string MusicVolumekey = "StepCarefully_MusicVolume";
    private const float DefaultVolume = 0.6f;

    private void Awake()
    {
        if(volumeSlider == null) 
           volumeSlider = GetComponentInChildren<Slider>();

        float initialVolume = GetInitialVolume();

        if(volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.wholeNumbers = false;
            volumeSlider.SetValueWithoutNotify(initialVolume);
            volumeSlider.onValueChanged.AddListener(OnSliderChanged);
        }

        UpdateLabel(initialVolume);
        
    }

    private void OnDestroy()
    {
        if(volumeSlider != null) 
          volumeSlider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    private float GetInitialVolume()
    {
        if(MusicManager.Instance != null) 
          return MusicManager.Instance.GetSavedVolumeOrDefault(DefaultVolume);

        return PlayerPrefs.HasKey(MusicVolumekey)  ? Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumekey)) : DefaultVolume;
    }

    private void OnSliderChanged(float value)
    {
        float clamped = Mathf.Clamp01(value);

        if(MusicManager.Instance != null)
          MusicManager.Instance.SetVolume(clamped);
        else 
          AudioListener.volume = clamped;

        UpdateLabel(clamped);
    }

    private void UpdateLabel(float value)
    {
        if(percentText != null) 
          percentText.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }
}
