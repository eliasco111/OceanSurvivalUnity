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
    /// Reference to the Exit button UI element.
    /// Assign in the Inspector: top-right Exit button.
    /// </summary>
    public Button exitButton;

    /// <summary>
    /// Called before the first frame update. Initializes references.
    /// </summary>
    private void Awake()
    {
        playerState = FindObjectOfType<PlayerState>();

        // Ensure hearts array is initialized
        if (heartImages == null || heartImages.Length == 0)
        {
            heartImages = new Image[0];
        }

        // Initialize heart visibility based on starting lives
        UpdateHeartVisuals();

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
}