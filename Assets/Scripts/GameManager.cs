using UnityEngine;

/// <summary>
/// Manages the global game loop and resets.
/// Listens for 'R' key press to reset state and clean up spawned objects.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>
    /// Reference to the PlayerState instance.
    /// </summary>
    private PlayerState playerState;

    /// <summary>
    /// Reference to the UIManager instance.
    /// </summary>
    private UIManager uiManager;

    /// <summary>
    /// Array of all active Spawner objects to clean up on reset.
    /// </summary>
    private Spawner[] allSpawners;

    /// <summary>
    /// Called before the first frame update. Initializes references.
    /// </summary>
    private void Awake()
    {
        playerState = FindObjectOfType<PlayerState>();
        uiManager = FindObjectOfType<UIManager>();

        // Find all Spawner instances in the scene
        allSpawners = FindObjectsOfType<Spawner>();
    }

    /// <summary>
    /// Called every frame. Listens for 'R' key press to reset the game.
    /// </summary>
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
        }
    }

    /// <summary>
    /// Resets the game state: restores PlayerState, cleans up spawned objects, updates UI.
    /// </summary>
    public void ResetGame()
    {
        // Reset player state
        if (playerState != null)
        {
            playerState.ResetState();
        }

        // Update UI to reflect new lives
        if (uiManager != null)
        {
            uiManager.UpdateHeartVisuals();
        }

        // Destroy all Spawner objects (which also destroy their spawned ObjectMover objects)
        if (allSpawners != null)
        {
            foreach (var spawner in allSpawners)
            {
                if (spawner != null)
                {
                    Destroy(spawner.gameObject);
                }
            }
            // Clear the array reference
            allSpawners = FindObjectsOfType<Spawner>();
        }
    }
}