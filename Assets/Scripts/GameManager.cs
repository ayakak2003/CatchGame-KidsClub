using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    public AudioClip collectSound;
    public AudioClip gameOverSound;
    public AudioClip gameLoopMusic;

    private int score = 0;
    private AudioSource audioSource;
    private AudioSource musicSource;

    void Awake()
    {
        instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);

        // Play the music quietly, again and again
        musicSource.clip = gameLoopMusic;
        musicSource.loop = true;
        musicSource.volume = 0.2f;
        musicSource.Play();
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = score.ToString();
        audioSource.PlayOneShot(collectSound);
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        finalScoreText.text = "Score: " + score;
        gameOverPanel.SetActive(true);

        // Stop the music, then play the game over sound
        musicSource.Stop();
        audioSource.PlayOneShot(gameOverSound);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
