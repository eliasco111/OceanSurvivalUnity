using UnityEngine;

/// <summary>
/// Holds all game constants for Ocean Survival 2D.
/// All numeric values should live here so they can be easily tuned and tested.
/// </summary>
public static class Tuning
{
    /// <summary>
    /// Initial number of lives for the player.
    /// </summary>
    public const int initialLives = 3;

    /// <summary>
    /// Player horizontal movement speed in units per second.
    /// </summary>
    public const float playerMoveSpeed = 5f;

    /// <summary>
    /// Enemy horizontal movement speed in units per second.
    /// </summary>
    public const float enemyMoveSpeed = 3f;

    /// <summary>
    /// Player shoot cooldown in seconds.
    /// </summary>
    public const float shootCooldown = 0.5f;

    /// <summary>
    /// X-axis screen boundary minimum (left).
    /// </summary>
    public const float minX = -8f;

    /// <summary>
    /// X-axis screen boundary maximum (right).
    /// </summary>
    public const float maxX = 8f;

    /// <summary>
    /// Y-axis screen boundary minimum (bottom).
    /// </summary>
    public const float minY = -4.5f;

    /// <summary>
    /// Y-axis screen boundary maximum (top).
    /// </summary>
    public const float maxY = 4.5f;

    /// <summary>
    /// Interval in seconds between enemy spawns.
    /// </summary>
    public const float spawnInterval = 2.0f;

    /// <summary>
    /// Horizontal speed of spawned objects in units per second.
    /// </summary>
    public const float objectMoveSpeed = 3.0f;

    /// <summary>
    /// Margin from screen edge where spawning begins.
    /// </summary>
    public const float spawnXMargin = 9.0f;

    /// <summary>
    /// Minimum Y position for spawning.
    /// </summary>
    public const float minSpawnY = -4.0f;

    /// <summary>
    /// Maximum Y position for spawning.
    /// </summary>
    public const float maxSpawnY = 4.0f;

    /// <summary>
    /// Score awarded for collecting a Food object.
    /// </summary>
    public const int scorePerFood = 10;

    /// <summary>
    /// Scale growth increment per Food collected.
    /// </summary>
    public const float scaleGrowthPerFood = 0.05f;
}