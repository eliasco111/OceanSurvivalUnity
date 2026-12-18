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
    /// Called before the first frame update. Initializes references.
    /// </summary>
    private void Awake()
    {
        playerState = FindObjectOfType<PlayerState>();
        uiManager = FindObjectOfType<UIManager>();
        playerController = FindObjectOfType<PlayerController>();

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

        // Check win/lose conditions each frame
        CheckWinLossConditions();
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

        // Show Game Over UI via UIManager
        if (uiManager != null)
        {
            uiManager.ShowGameOver();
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

        // Show Win UI via UIManager
        if (uiManager != null)
        {
            uiManager.ShowWin();
        }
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

        // Hide End Game panels via UIManager
        if (uiManager != null)
        {
            uiManager.HideEndGamePanels();
        }

        // Update heart visuals to show 3 lives
        if (uiManager != null)
        {
            uiManager.UpdateHeartVisuals(3);
        }
    }

    /// <summary>
    /// Called each frame to check win/lose conditions.
    /// </summary>
    private void CheckWinLossConditions()
    {
        // Check Lose condition: lives reach 0
        if (playerState != null && playerState.currentLives <= 0)
        {
            TriggerLose();
        }

        // Check Win condition: score reaches winScore
        if (playerState != null && playerState.score >= Tuning.winScore)
        {
            TriggerWin();
        }
    }
}