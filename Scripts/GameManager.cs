using Unity.Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Animator playerAnimator;
    public bool isGameRunning = false;
    public bool hadGameStarted = false;

    public int maxLives = 3;

    public int currentLives;

    [Header ("Cameras")]
    public CinemachineCamera gameplayCamera;

    private void Awake()
    {
        gameplayCamera.Priority = 0;
        // Ensure only one GameManager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Optional: keep across scenes
    }

    private void Start()
    {
        currentLives = maxLives;
        UIManager.Instance.UpdateHealthUI();
    }

    public void StartGame()
    {
        isGameRunning = true;
        hadGameStarted = true;
        gameplayCamera.Priority = 10;
        // Example: load gameplay scene or enable gameplay
        // SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }

    public void ReduceLife(int amount)
    {
        currentLives -= amount;
        currentLives = Mathf.Clamp(currentLives, 0, maxLives);

        UIManager.Instance.UpdateHealthUI();

        if (currentLives <= 0)
        {
            Debug.Log("Game Over!");
            GameOver();
        }
    }

    public bool IncreaseLife(int amount)
    {
        if (currentLives == maxLives)
        {
            UIManager.Instance.ShowPopup("Health is already full!", 2f);
            return false;
        }
        currentLives += amount;
        UIManager.Instance.UpdateHealthUI();
        return true;
    }

    public void GameOver()
    {  
        OnPause();
        PlayerMovement.Instance.PlayDeathAnimation();
        UIManager.Instance.ShowGameOver();
        gameplayCamera.GetComponent<CinemachineOrbitalFollow>().TargetOffset.y = 2.0f;
        VolumeManager.Instance.StopSegment();
    }

    public void OnPause()
    {
        isGameRunning = false;
        gameplayCamera.GetComponent<CinemachineInputAxisController>().enabled = false;
    }

    public void OnResume()
    {
        isGameRunning = true;
        gameplayCamera.GetComponent<CinemachineInputAxisController>().enabled = true;
    }


    
}