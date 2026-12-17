using UnityEngine;

/// <summary>
/// Spawns objects at random intervals and sides, with horizontal movement.
/// All parameters reference Tuning.cs constants.
/// </summary>
public class Spawner : MonoBehaviour
{
    /// <summary>
    /// Types of objects that can be spawned.
    /// </summary>
    public enum ObjectType
    {
        Food,
        Garbage,
        Predator
    }

    /// <summary>
    /// Reference to the prefab or logic for what to spawn.
    /// In this minimal implementation, we log what would be spawned.
    /// </summary>
    // In a full project, this would be: public GameObject[] spawnPrefabs;

    /// <summary>
    /// Timer to track spawn intervals.
    /// </summary>
    private float timer;

    /// <summary>
    /// Called every frame. Updates spawn timer and spawning logic.
    /// </summary>
    private void Update()
    {
        // Accumulate time delta
        timer += Time.deltaTime;

        // Check if it's time to spawn
        if (timer >= Tuning.spawnInterval)
        {
            // Reset timer
            timer -= Tuning.spawnInterval;

            // Select random ObjectType
            ObjectType type = (ObjectType)Random.Range(0, System.Enum.GetNames(typeof(ObjectType)).Length);

            // Select random side: left (-spawnXMargin) or right (+spawnXMargin)
            bool spawnLeft = Random.value < 0.5f;
            float spawnX = spawnLeft ? -Tuning.spawnXMargin : Tuning.spawnXMargin;

            // Select random Y position between minSpawnY and maxSpawnY
            float spawnY = Random.Range(Tuning.minSpawnY, Tuning.maxSpawnY);

            // Log what would spawn (in a full project, Instantiate a prefab here)
            Debug.Log($"Spawner: Would spawn {type} at ({spawnX:F1}, {spawnY:F1})");

            // TODO: Instantiate prefab at new Vector2(spawnX, spawnY)
        }
    }
}

/// <summary>
/// Simple component to move spawned objects horizontally across the screen.
/// Attach to spawned object prefabs.
/// </summary>
public class ObjectMover : MonoBehaviour
{
    /// <summary>
    /// Called every frame. Moves object horizontally and destroys when off-screen.
    /// </summary>
    private void Update()
    {
        // Move horizontally using Tuning.objectMoveSpeed * Time.deltaTime
        float moveX = Tuning.objectMoveSpeed * Time.deltaTime;

        // Move object (assumes movement along X-axis)
        transform.position += new Vector3(moveX, 0, 0) * Time.deltaTime;

        // Destroy object once it crosses the opposite boundary
        // If moving right (positive X), destroy when past maxX
        // If moving left (negative X), destroy when past minX
        // For simplicity, we'll destroy when |x| > maxX + spawnXMargin
        if (transform.position.x > Tuning.maxX + Tuning.spawnXMargin ||
            transform.position.x < -Tuning.maxX - Tuning.spawnXMargin)
        {
            Destroy(gameObject);
        }
    }
}