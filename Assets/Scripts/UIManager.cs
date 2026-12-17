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
    /// Array of heart sprite renderers to show/hide based on lives.
    /// Assign in the Inspector: top-left heart icons.
    /// </summary>
    public SpriteRenderer[] hearts;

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
        if (hearts == null || hearts.Length == 0)
        {
            hearts = new SpriteRenderer[0];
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
    /// Updates heart sprite visibility/alpha based on currentLives.
    /// Show the first 'lives' hearts, hide the rest.
    /// </summary>
    private void UpdateHeartVisuals()
    {
        if (playerState == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < playerState.currentLives)
            {
                // Show heart: enable and set alpha to 1
                hearts[i].enabled = true;
                Color c = hearts[i].color;
                c.a = 1f;
                hearts[i].color = c;
            }
            else
            {
                // Hide heart: disable
                hearts[i].enabled = false;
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