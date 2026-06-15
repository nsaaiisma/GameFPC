using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public Dropdown graphicsDropdown;
    public Toggle fullscreenToggle;

    void Start()
    {
        LoadSettings();

        volumeSlider.onValueChanged.AddListener(SetVolume);
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        graphicsDropdown.onValueChanged.AddListener(SetGraphics);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    // ===== VOLUME =====
    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("volume", value);
    }

    // ===== SENSITIVITY =====
    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("sensitivity", value);
    }

    // ===== GRAPHICS =====
    public void SetGraphics(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt("graphics", index);
    }

    // ===== FULLSCREEN =====
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("fullscreen", isFullscreen ? 1 : 0);
    }

    // ===== LOAD SETTINGS =====
    void LoadSettings()
    {
        float volume = PlayerPrefs.GetFloat("volume", 1f);
        float sensitivity = PlayerPrefs.GetFloat("sensitivity", 5f);
        int graphics = PlayerPrefs.GetInt("graphics", 1);
        int fullscreen = PlayerPrefs.GetInt("fullscreen", 1);

        volumeSlider.value = volume;
        sensitivitySlider.value = sensitivity;
        graphicsDropdown.value = graphics;
        fullscreenToggle.isOn = fullscreen == 1;

        AudioListener.volume = volume;
        QualitySettings.SetQualityLevel(graphics);
        Screen.fullScreen = fullscreen == 1;
    }
}