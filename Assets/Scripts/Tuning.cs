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
}