using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages UI elements for the player state.
/// Binds heart UI sprites to Tuning.initialLives and updates alpha/visibility.
/// Hooks the Exit button to Application.Quit().
/// </summary>
public class UIManager : MonoBehaviour
{
    /// <summary>
    /// Reference to the PlayerState instance.
    /// </summary>
    private PlayerState playerState;

    /// <summary>
    /// Array of heart UI images to show/hide based on lives.
    /// Assign in the Inspector: top-left heart icons (UI Image components).
    /// </summary>
    public Image[] heartImages;

    /// <summary>
    /// Reference to the Game Over panel GameObject.
    /// Assign in the Inspector: Game Over panel under Canvas.
    /// </summary>
    public GameObject gameOverPanel;

    /// <summary>
    /// Reference to the Win panel GameObject.
    /// Assign in the Inspector: Win panel under Canvas.
    /// </summary>
    public GameObject winPanel;

    /// <summary>
    /// Reference to the Exit button UI element.
    /// Assign in the Inspector: top-right Exit button.
    /// </summary>
    public Button exitButton;

    /// <summary>
    /// Called before the first frame update. Initializes references and creates default UI panels if missing.
    /// </summary>
    private void Awake()
    {
        playerState = FindObjectOfType<PlayerState>();

        // Ensure heart images array is initialized
        if (heartImages == null || heartImages.Length == 0)
        {
            heartImages = new Image[0];
        }

        // Ensure UI panels exist (create default if not assigned)
        Transform canvasTransform = FindCanvasTransform();
        if (canvasTransform != null)
        {
            if (gameOverPanel == null)
                gameOverPanel = CreateDefaultGameOverPanel(canvasTransform);
            if (winPanel == null)
                winPanel = CreateDefaultWinPanel(canvasTransform);
        }

        // Initialize heart visibility based on starting lives
        UpdateHeartVisuals();

        // Ensure panels are hidden at start
        HideEndGamePanels();

        // Add listener to Exit button
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnExitClick);
        }
    }

    /// <summary>
    /// Updates heart UI image visibility/alpha based on currentLives.
    /// Show the first 'lives' hearts, hide the rest.
    /// </summary>
    /// <param name="currentLives">Current player lives (optional; uses playerState.currentLives if not provided)</param>
    public void UpdateHeartVisuals(int currentLives = -1)
    {
        if (playerState == null) return;

        int lives = (currentLives >= 0) ? currentLives : playerState.currentLives;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < lives)
            {
                // Show heart: enable and set alpha to 1
                heartImages[i].enabled = true;
                heartImages[i].color = Color.white;
            }
            else
            {
                // Hide heart: disable
                heartImages[i].enabled = false;
            }
        }
    }

    /// <summary>
    /// Called when the Exit button is clicked.
    /// Quits the application (Editor/Portal build).
    /// </summary>
    private void OnExitClick()
    {
        // In the Editor, quit the play mode session
        // In a built player, quit the application
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>
    /// Called every frame. Updates heart visuals to reflect currentLives.
    /// </summary>
    private void Update()
    {
        UpdateHeartVisuals();
    }

    /// <summary>
    /// Finds the main Canvas transform in the scene.
    /// </summary>
    /// <returns>Canvas transform, or null if not found.</returns>
    private Transform FindCanvasTransform()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
            return canvas.transform;
        return null;
    }

    /// <summary>
    /// Creates a default Game Over panel under the Canvas if one is not already assigned.
    /// </summary>
    /// <param name="canvasTransform">The Canvas transform to parent the panel under.</param>
    /// <returns>The created Game Over panel.</returns>
    private GameObject CreateDefaultGameOverPanel(Transform canvasTransform)
    {
        GameObject panel = new GameObject("GameOverPanel");
        panel.transform.SetParent(canvasTransform, false);

        // Add Image component as background
        Image backgroundImage = panel.AddComponent<Image>();
        backgroundImage.color = new Color(0f, 0f, 0f, 0.7f);

        // Create a child GameObject for the label text
        GameObject textGO = new GameObject("GameOverText");
        textGO.transform.SetParent(panel.transform, false);

        // Attach the Text component to the child GameObject
        Text loseText = textGO.AddComponent<Text>();
        // Use built-in LegacyRuntime font resource as fallback (avoids CS0117)
        loseText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        loseText.text = "You're swimming with the fishes! - You Lose";
        loseText.color = Color.red;
        loseText.fontSize = 32;
        loseText.alignment = TextAnchor.MiddleCenter;

        // Center and scale the text RectTransform properly
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = new Vector2(600, 100);
        textRect.anchoredPosition = Vector2.zero;

        // RectTransform for the panel layout
        RectTransform rectTransform = panel.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = new Vector2(400, 200);
        rectTransform.anchoredPosition = Vector2.zero;

        // Ensure the panel's Image does not intercept UI clicks
        Image panelImage = panel.GetComponent<Image>();
        if (panelImage != null) panelImage.raycastTarget = false;

        return panel;
    }

    /// <summary>
    /// Creates a default Win panel under the Canvas if one is not already assigned.
    /// </summary>
    /// <param name="canvasTransform">The Canvas transform to parent the panel under.</param>
    /// <returns>The created Win panel.</returns>
    private GameObject CreateDefaultWinPanel(Transform canvasTransform)
    {
        GameObject win = new GameObject("WinPanel");
        win.transform.SetParent(canvasTransform, false);

        // Add Image component as background
        Image backgroundImage = win.AddComponent<Image>();
        backgroundImage.color = new Color(0f, 0f, 0f, 0.7f);

        // Create a child GameObject for the label text
        GameObject winTextGO = new GameObject("WinText");
        winTextGO.transform.SetParent(win.transform, false);

        // Attach the Text component to the child GameObject
        Text winText = winTextGO.AddComponent<Text>();
        // Use built-in LegacyRuntime font resource as fallback (avoids CS0117)
        winText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        winText.text = "You have become the apex predator - You Win!";
        winText.color = new Color(0.5f, 0.8f, 0.1f); // bright green/gold
        winText.fontSize = 32;
        winText.alignment = TextAnchor.MiddleCenter;

        // Center and scale the text RectTransform properly
        RectTransform winTextRect = winTextGO.GetComponent<RectTransform>();
        winTextRect.anchorMin = Vector2.zero;
        winTextRect.anchorMax = Vector2.one;
        winTextRect.sizeDelta = new Vector2(600, 100);
        winTextRect.anchoredPosition = Vector2.zero;

        // RectTransform for the panel layout
        RectTransform rectTransform = win.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = new Vector2(400, 200);
        rectTransform.anchoredPosition = Vector2.zero;

        // Ensure the panel's Image does not intercept UI clicks
        Image winImage = win.GetComponent<Image>();
        if (winImage != null) winImage.raycastTarget = false;

        return win;
    }

    /// <summary>
    /// Shows the Game Over panel and hides the Win panel.
    /// </summary>
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            // Ensure exit button is on top of the overlay
            if (exitButton != null) exitButton.transform.SetAsLastSibling();
        }
        if (winPanel != null) winPanel.SetActive(false);
    }

    /// <summary>
    /// Shows the Win panel and hides the Game Over panel.
    /// </summary>
    public void ShowWin()
    {
        if (winPanel != null) winPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        // Ensure exit button is on top of the overlay
        if (exitButton != null) exitButton.transform.SetAsLastSibling();
    }

    /// <summary>
    /// Hides both the Game Over and Win panels.
    /// </summary>
    public void HideEndGamePanels()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (winPanel != null)
            winPanel.SetActive(false);
    }
}