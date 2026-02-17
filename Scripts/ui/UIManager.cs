using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header ("Game Over")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private AudioClip gameOverSound;
    

    [Header("Pause")]
    [SerializeField] private GameObject pauseScreen;

    private void Awake()
    {
        gameOverScreen.SetActive(false);
        pauseScreen.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
           
            PauseGame(!pauseScreen.activeInHierarchy);
        }
    }

    #region Game Over
    
    public void GameOver()
    {
        gameOverScreen.SetActive(true);
        sManager.instance.PlaySound(gameOverSound);
    }

    
    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void begin()
    {
        SceneManager.LoadScene("Level");
    }

    
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    
    public void Quit()
    {
        Application.Quit(); 

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    #endregion

    #region Pause
    public void PauseGame(bool status)
    {
        
        pauseScreen.SetActive(status);

        
        if (status)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }
    public void ChangeSound()
    {
        
        sManager.instance.ChangeSound(0.2f);
    }
    public void MusicVolume()
    {
        sManager.instance.ChangeMusicVolume(0.2f);
    }
    
    #endregion
}