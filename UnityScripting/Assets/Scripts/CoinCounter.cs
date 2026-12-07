using UnityEngine;
using UnityEngine.SceneManagement;

public class CoinCounter : MonoBehaviour
{
    private const int DefaultStartingLives = 5;

    [SerializeField] private int startingLives = DefaultStartingLives;

    private static int collectedCoins;
    private static int livesRemaining = DefaultStartingLives;
    private static bool gameOver;
    private static CoinCounter instance;

    private void Awake()
    {
        instance = this;
        ResetGameState();
    }

    public static void RegisterPickup()
    {
        if (gameOver)
        {
            return;
        }

        collectedCoins++;
    }

    public static void ResetGameState()
    {
        collectedCoins = 0;
        livesRemaining = instance != null
            ? Mathf.Max(1, instance.startingLives)
            : DefaultStartingLives;
        gameOver = false;
        Time.timeScale = 1.0f;
    }

    public static bool RegisterDeath()
    {
        if (gameOver)
        {
            return false;
        }

        livesRemaining = Mathf.Max(0, livesRemaining - 1);
        if (livesRemaining == 0)
        {
            gameOver = true;
            Time.timeScale = 0.0f;
            return false;
        }

        return true;
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(16.0f, 16.0f, 190.0f, 68.0f), string.Empty);
        GUI.Label(new Rect(28.0f, 24.0f, 170.0f, 24.0f), "Coins: " + collectedCoins);
        GUI.Label(new Rect(28.0f, 48.0f, 170.0f, 24.0f), "Lives: " + livesRemaining);

        if (!gameOver)
        {
            return;
        }

        Color previousColor = GUI.color;
        GUI.color = new Color(0.0f, 0.0f, 0.0f, 0.7f);
        GUI.DrawTexture(new Rect(0.0f, 0.0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previousColor;

        float panelWidth = 340.0f;
        float panelHeight = 180.0f;
        Rect panel = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight);
        GUI.Box(panel, string.Empty);
        GUI.Label(new Rect(panel.x + 24.0f, panel.y + 24.0f, panelWidth - 48.0f, 36.0f), "GAME OVER");
        GUI.Label(new Rect(panel.x + 24.0f, panel.y + 64.0f, panelWidth - 48.0f, 28.0f), "You ran out of lives.");
        if (GUI.Button(new Rect(panel.x + 80.0f, panel.y + 112.0f, panelWidth - 160.0f, 36.0f), "Restart"))
        {
            RestartLevel();
        }
    }

    private static void RestartLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
