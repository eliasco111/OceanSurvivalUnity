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
    /// Trigger Game Over state: disable player movement, keep spawning, show Game Over UI.
    /// </summary>
    public void TriggerLose()
    {
        // Disable player movement
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // DO NOT call Spawner.StopSpawning() - Spawner MUST keep spawning items when losing

        // Show Game Over UI via UIManager
        if (uiManager != null)
        {
            uiManager.ShowGameOver();
            uiManager.UpdateHeartVisuals(0);
        }
    }

    /// <summary>
    /// Trigger Win state: stop spawning, disable hazards, player remains enabled, show Win UI.
    /// </summary>
    public void TriggerWin()
    {
        // Call Spawner.StopSpawning() - Spawner MUST stop spawning items when winning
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

        // Disable hazards 
        GameObject[] garbages = GameObject.FindGameObjectsWithTag("Garbage");
        foreach (var garbage in garbages)
        {
            garbage.SetActive(false);
        }

        // PlayerController remains ENABLED so player can keep swimming around
        if (playerController != null)
        {
            playerController.enabled = true;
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