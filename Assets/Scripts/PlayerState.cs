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
        score = 0;
        currentScale = Vector3.one;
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
                HandlePredatorCollision();
                if (uiManager != null)
                {
                    uiManager.UpdateHeartVisuals();
                }
                Destroy(other.gameObject);
                break;
        }
    }

    /// <summary>
    /// Increases score by Tuning.scorePerFood and scale by Tuning.scaleGrowthPerFood.
    /// Meant to be called from collision event handlers.
    /// </summary>
    public void HandleFoodCollision()
    {
        score += Tuning.scorePerFood;
        currentScale += new Vector3(Tuning.scaleGrowthPerFood, Tuning.scaleGrowthPerFood, Tuning.scaleGrowthPerFood);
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
    /// Resets all state to initial values.
    /// </summary>
    public void ResetState()
    {
        currentLives = Tuning.initialLives;
        score = 0;
        currentScale = Vector3.one;
    }
}


