using UnityEngine;
using UnityEngine.UI;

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
    /// Reference to the PlayerController instance.
    /// </summary>
    private PlayerController playerController;

    /// <summary>
    /// Reference to the Win/Lose UI canvases.
    /// </summary>
    public GameObject gameOverUI;
    public GameObject winUI;

    /// <summary>
    /// Called before the first frame update. Initializes references.
    /// </summary>
    private void Awake()
    {
        playerState = FindObjectOfType<PlayerState>();
        uiManager = FindObjectOfType<UIManager>();
        playerController = FindObjectOfType<PlayerController>();

        // Find all Spawner instances in the scene
        allSpawners = FindObjectsOfType<Spawner>();

        // Ensure UI panels are hidden at start
        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (winUI != null) winUI.SetActive(false);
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
    /// Trigger Game Over state: disable player, stop spawning, show Game Over UI.
    /// </summary>
    public void TriggerLose()
    {
        // Disable player movement
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Stop spawning
        if (allSpawners != null)
        {
            foreach (var spawner in allSpawners)
            {
                if (spawner != null)
                {
                    spawner.StopSpawning();
                }
            }
        }

        // Show Game Over UI
        if (gameOverUI != null) gameOverUI.SetActive(true);

        // Update heart visuals to show 0 lives
        if (uiManager != null)
        {
            uiManager.UpdateHeartVisuals(0);
        }
    }

    /// <summary>
    /// Trigger Win state: stop spawning, disable hazards, show Win UI.
    /// </summary>
    public void TriggerWin()
    {
        // Stop spawning
        if (allSpawners != null)
        {
            foreach (var spawner in allSpawners)
            {
                if (spawner != null)
                {
                    spawner.StopSpawning();
                }
            }
        }

        // Disable hazards (predators, etc.)
        // Find all predator objects and disable them
        GameObject[] predators = GameObject.FindGameObjectsWithTag("Predator");
        foreach (var predator in predators)
        {
            predator.SetActive(false);
        }

        // Show Win UI
        if (winUI != null) winUI.SetActive(true);
    }

    /// <summary>
    /// Resets the game state: restores PlayerState, cleans up spawned objects, updates UI.
    /// </summary>
    public void ResetGame()
    {
        // Clear all spawned items and reset spawner
        if (allSpawners != null)
        {
            foreach (var spawner in allSpawners)
            {
                if (spawner != null)
                {
                    spawner.ClearAllSpawnedItems();
                    spawner.ResetSpawner();
                }
            }
        }

        // Reset player state
        if (playerState != null)
        {
            playerState.ResetState();
        }

        // Re-enable player movement
        if (playerController != null)
        {
            playerController.enabled = true;
        }

        // Hide Win/Lose UI panels
        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (winUI != null) winUI.SetActive(false);

        // Update heart visuals to show 3 lives
        if (uiManager != null)
        {
            uiManager.UpdateHeartVisuals(3);
        }
    }
}