using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using Unity.VisualScripting;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    private bool popupShowing = false;
    private bool musicEnabled = true;
    private bool sfxEnabled = true;
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    public GameObject gameOverPanel;
    public GameObject popupPanel;

    public GameObject hudPanel;
    public GameObject pausePanel;

    [Header("Cameras")]
    public CinemachineCamera menuCamera;

    [Header("Health UI")]
    public RawImage[] healthHearts;

    [Header("Stamina UI")]
    public RawImage[] staminaHearts;

    [Header("Volume Sliders")]
    public Slider settingsVolumeSlider;
    public Slider pauseVolumeSlider;

    [Header("Settings Buttons")]
    public Button settingsMusicToggleButton;
    public Button settingsSfxToggleButton;
    public Button pauseMusicToggleButton;
    public Button pauseSfxToggleButton;

    [Header("Icons")]
    public Sprite onIcon;
    public Sprite offIcon;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        menuCamera.Priority = 10;
        ShowMainMenu(); // Start with main menu visible
        UpdateSettingsIcons();
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePauseMenu();
        }
        if (GameManager.Instance.isGameRunning == false && mainMenuPanel.activeSelf == false)
        {
            ApplySettings();
        }
    }

    private void TogglePauseMenu()
    {
        if (GameManager.Instance.isGameRunning)
        {
            ShowPauseMenu();
        }
        else if (pausePanel.activeSelf) // already paused
        {
            OnResume();
        }

    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        hudPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        popupPanel.SetActive(false);
        pausePanel.SetActive(false);
    }

    public void ShowSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OnPlayClicked()
    {
        GameManager.Instance.isGameRunning = true;
        menuCamera.Priority = 0;
        mainMenuPanel.SetActive(false);
        pausePanel.SetActive(false);
        GameManager.Instance.StartGame();
        hudPanel.SetActive(true);
    }

    public void OnSettingsClicked()
    {
        Debug.Log("Settings clicked!");
        ShowSettings();
    }

    public void OnQuitClicked()
    {
        Debug.Log("Quit clicked!");
        GameManager.Instance.QuitGame();
    }

    public void UpdateHealthUI()
    {
        for (int i = 0; i < healthHearts.Length; i++)
        {
            if (i < GameManager.Instance.currentLives)
                healthHearts[i].enabled = true;
            else
                healthHearts[i].enabled = false;
        }
    }

    private void UpdateSettingsIcons()
    {
        settingsMusicToggleButton.image.sprite = musicEnabled ? onIcon : offIcon;
        settingsSfxToggleButton.image.sprite = sfxEnabled ? onIcon : offIcon;
        pauseMusicToggleButton.image.sprite = musicEnabled ? onIcon : offIcon;
        pauseSfxToggleButton.image.sprite = sfxEnabled ? onIcon : offIcon;
    }

    public void toggleMusic()
    {
        musicEnabled = !musicEnabled;
        UpdateSettingsIcons();
    }

    public void toggleSFX()
    {
        sfxEnabled = !sfxEnabled;
        UpdateSettingsIcons();
    }

    public void ShowGameOver()
    {
        hudPanel.SetActive(false);
        gameOverPanel.SetActive(true);
    }

    public void ShowPopup(string message, float seconds)
    {
        if (popupShowing)
            return;
        TextMeshPro popupText = popupPanel.GetComponentInChildren<TextMeshPro>();
        if (popupText != null)
        {
            popupText.text = message;
        }
        popupPanel.SetActive(true);
        popupShowing = true;

        // Start coroutine to hide after delay
        StartCoroutine(HideAfterSeconds(seconds));
    }

    private IEnumerator HideAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        popupPanel.SetActive(false);
        popupShowing = false;
    }

    public void ShowPauseMenu()
    {
        GameManager.Instance.OnPause();
        hudPanel.SetActive(false);
        pausePanel.SetActive(true);
    }
    public void OnSettingsClosed()
    {
        ShowMainMenu();
        pauseVolumeSlider.value = settingsVolumeSlider.value;
    }

    public void OnResume()
    {
        GameManager.Instance.OnResume();
        OnPlayClicked();
        settingsVolumeSlider.value = pauseVolumeSlider.value;
    }

    private void ApplySettings()
    {
        if (GameManager.Instance.hadGameStarted)
            VolumeManager.Instance.volumeLevel = pauseVolumeSlider.value;
        else
            VolumeManager.Instance.volumeLevel = settingsVolumeSlider.value;
        // Apply music and SFX settings here
        VolumeManager.Instance.EnableMusic(musicEnabled);
        VolumeManager.Instance.EnableSFX(sfxEnabled);
    }
}