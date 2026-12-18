using UnityEngine;

/// <summary>
/// Manages player state including lives, score, and scale growth.
/// All values and modifications reference Tuning.cs constants exclusively.
/// </summary>
public class PlayerState : MonoBehaviour
{
    /// <summary>
    /// Current player lives. Initialized to Tuning.initialLives.
    /// </summary>
    public int currentLives;

    /// <summary>
    /// Current player score. Initialized to 0.
    /// </summary>
    public int score;

    /// <summary>
    /// Current player scale factor. Initialized to Vector3.one.
    /// </summary>
    public Vector3 currentScale;

    /// <summary>
    /// Reference to the SpriteRenderer for scale application (if needed).
    /// </summary>
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// Reference to the UIManager instance.
    /// </summary>
    private UIManager uiManager;

    /// <summary>
    /// Called before the first frame update. Initializes state.
    /// </summary>
    private void Awake()
    {
        currentLives = Tuning.initialLives;
        score = Tuning.initialScore;
        currentScale = Vector3.one * Tuning.initialPlayerScale;
        transform.localScale = Vector3.one * Tuning.initialPlayerScale;
        spriteRenderer = GetComponent<SpriteRenderer>();
        uiManager = FindObjectOfType<UIManager>();
    }

    /// <summary>
    /// Called when a trigger enters the player collider.
    /// Switches on the trigger tag to dispatch to the appropriate handler.
    /// </summary>
    /// <param name="other">The Collider2D entering the trigger.</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.gameObject.tag)
        {
            case "Food":
                HandleFoodCollision();
                Destroy(other.gameObject);
                break;
            case "Garbage":
                HandleGarbageCollision();
                if (uiManager != null)
                {
                    uiManager.UpdateHeartVisuals();
                }
                Destroy(other.gameObject);
                break;
            case "Predator":
                HandlePredatorCollision(other.gameObject);
                if (uiManager != null)
                {
                    uiManager.UpdateHeartVisuals();
                }
                Destroy(other.gameObject);
                break;
        }
    }

    /// <summary>
    /// Increases score by Tuning.scorePerFood and multiplies scale by Tuning.growthFactor.
    /// Meant to be called from collision event handlers (Apex Mode).
    /// </summary>
    public void HandleFoodCollision()
    {
        score += Tuning.scorePerFood;
        transform.localScale *= Tuning.growthFactor;
        currentScale = transform.localScale;
    }

    /// <summary>
    /// Decreases currentLives by 1, clamped to a minimum of 0.
    /// Meant to be called from collision event handlers.
    /// </summary>
    public void HandleGarbageCollision()
    {
        currentLives = Mathf.Max(currentLives - 1, 0);
    }

    /// <summary>
    /// Sets currentLives to 0 (instant Game Over).
    /// Meant to be called from collision event handlers.
    /// </summary>
    public void HandlePredatorCollision()
    {
        currentLives = 0;
    }

    /// <summary>
    /// Handles predator collision with Apex Mode logic.
    /// Compares player scale vs predator scale.
    /// If Player Scale > Predator Scale (Apex Mode): eats predator (+score, +growth) and destroys predator.
    /// If Player Scale <= Predator Scale: loses all lives, Game Over.
    /// </summary>
    /// <param name="predator">The predator game object that collided with the player.</param>
    public void HandlePredatorCollision(GameObject predator)
    {
        // Compare player scale with predator base scale
        float playerScaleX = transform.localScale.x;
        float predatorScale = Tuning.predatorBaseScale;

        if (playerScaleX > predatorScale)
        {
            // Apex Mode: Player is larger than predator - eat the predator!
            HandleFoodCollision();
            Destroy(predator);
        }
        else
        {
            // Player is smaller or equal - lose all lives
            currentLives = 0;
        }
    }

    /// <summary>
    /// Resets all state to initial values.
    /// </summary>
    public void ResetState()
    {
        currentLives = Tuning.initialLives;
        score = Tuning.initialScore;
        currentScale = Vector3.one * Tuning.initialPlayerScale;
        transform.localScale = Vector3.one * Tuning.initialPlayerScale;
        // Recenter player at center of screen
        transform.position = Vector3.zero;
    }
}
