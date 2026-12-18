using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Fast EditMode unit tests for PlayerState collision outcomes and reset logic.
/// All values reference Tuning.cs constants; no scene loading or yield return required.
/// </summary>
[TestFixture]
public class PlayerStateTests
{
    /// <summary>
    /// Test 1: HandleFoodCollision increases score by scorePerFood and scale by scaleGrowthPerFood.
    /// Expected: score = 10, scale = (1.05, 1.05, 1.05)
    /// </summary>
    [Test]
    public void FoodCollision_IncreasesScoreAndScale()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();
        float initialScale = 1.0f;

        // Act
        playerState.HandleFoodCollision();

        // Assert
        Assert.AreEqual(Tuning.scorePerFood, playerState.score, "Score should equal scorePerFood");
        Assert.AreEqual(1.05f, playerState.currentScale.x, "Scale X should be 1.05");
        Assert.AreEqual(1.05f, playerState.currentScale.y, "Scale Y should be 1.05");
        Assert.AreEqual(1.05f, playerState.currentScale.z, "Scale Z should be 1.05");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
    }

    /// <summary>
    /// Test 2: HandleGarbageCollision decreases lives by 1, clamped to minimum 0.
    /// Calling it (initialLives - 1) times should leave lives at 1,
    // and one more call should clamp at 0.
    /// </summary>
    [Test]
    public void GarbageCollision_ClampsLivesAtZero()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();

        // Act & Assert: call (initialLives - 1) = 2 times, lives should be 1
        playerState.HandleGarbageCollision();
        Assert.AreEqual(Tuning.initialLives - 1, playerState.currentLives, "Lives should be initialLives - 1 after 1 garbage collision");

        playerState.HandleGarbageCollision();
        Assert.AreEqual(Tuning.initialLives - 2, playerState.currentLives, "Lives should be initialLives - 2 after 2 garbage collisions");

        // Call one more time to test clamping at 0
        playerState.HandleGarbageCollision();
        Assert.AreEqual(0, playerState.currentLives, "Lives should be clamped at 0 after exceeding initialLives");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
    }

    /// <summary>
    /// Test 3: HandlePredatorCollision sets lives to 0 instantly.
    /// </summary>
    [Test]
    public void PredatorCollision_SetsLivesToZero()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();

        // Act
        playerState.HandlePredatorCollision();

        // Assert
        Assert.AreEqual(0, playerState.currentLives, "Lives should be 0 after predator collision");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
    }

    /// <summary>
    /// Test 4: ResetState restores currentLives, score, and scale to initial values.
    /// </summary>
    [Test]
    public void ResetState_RestoresAllValues()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();

        // Act: Modify values
        playerState.score = 999;
        playerState.currentLives = 1;
        playerState.currentScale = new Vector3(2.0f, 2.0f, 2.0f);

        // Call Reset
        playerState.ResetState();

        // Assert
        Assert.AreEqual(Tuning.initialLives, playerState.currentLives, "Lives should reset to initialLives");
        Assert.AreEqual(0, playerState.score, "Score should reset to 0");
        Assert.AreEqual(Vector3.one, playerState.currentScale, "Scale should reset to Vector3.one");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
    }

    /// <summary>
    /// Test 5: Initial player scale is Tuning.initialPlayerScale (0.333f).
    /// </summary>
    [Test]
    public void InitialPlayerScale_IsCorrect()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();

        // Assert
        Assert.AreEqual(Tuning.initialPlayerScale, playerState.currentScale.x, "Initial player scale X should be Tuning.initialPlayerScale");
        Assert.AreEqual(Tuning.initialPlayerScale, playerState.currentScale.y, "Initial player scale Y should be Tuning.initialPlayerScale");
        Assert.AreEqual(Tuning.initialPlayerScale, playerState.currentScale.z, "Initial player scale Z should be Tuning.initialPlayerScale");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
    }

    /// <summary>
    /// Test 6: HandleFoodCollision increases score by foodScoreValue and multiplies scale by growthFactor.
    /// </summary>
    [Test]
    public void FoodCollision_IncreasesScoreAndScale()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();

        // Act
        playerState.HandleFoodCollision();

        // Assert
        Assert.AreEqual(Tuning.foodScoreValue, playerState.score, "Score should equal foodScoreValue");
        Assert.AreEqual(Tuning.initialPlayerScale * Tuning.growthFactor, playerState.currentScale.x, "Scale X should be initialScale * growthFactor");
        Assert.AreEqual(Tuning.initialPlayerScale * Tuning.growthFactor, playerState.currentScale.y, "Scale Y should be initialScale * growthFactor");
        Assert.AreEqual(Tuning.initialPlayerScale * Tuning.growthFactor, playerState.currentScale.z, "Scale Z should be initialScale * growthFactor");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
    }

    /// <summary>
    /// Test 7: Apex predator eating - player with larger scale eats predator and gains score/growth.
    /// </summary>
    [Test]
    public void ApexPredator_Eating()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();
        var predator = new GameObject();
        predator.AddComponent<SpriteRenderer>(); // Just need the game object with tag

        // Set player scale to be larger than predatorBaseScale (1.0f)
        playerState.transform.localScale = new Vector3(2.0f, 2.0f, 2.0f);
        playerState.currentScale = playerState.transform.localScale;

        // Act
        playerState.HandlePredatorCollision(predator);

        // Assert - should have eaten the predator: score increased and scale grown
        Assert.IsTrue(playerState.score > 0, "Score should have been increased after eating predator");
        Assert.IsTrue(playerState.currentScale.x > 2.0f, "Player scale should have grown after eating predator");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
        Object.DestroyImmediate(predator);
    }

    /// <summary>
    /// Test 8: Win condition - score reaches winScore (150).
    /// </summary>
    [Test]
    public void WinCondition_ReachesWinScore()
    {
        // Arrange
        var playerState = new GameObject().AddComponent<PlayerState>();

        // Act: Add enough score to reach winScore
        // Each food is worth foodScoreValue (10), need 15 foods to reach 150
        for (int i = 0; i < 15; i++)
        {
            playerState.HandleFoodCollision();
        }

        // Assert
        Assert.AreEqual(Tuning.winScore, playerState.score, "Score should reach winScore");

        // Cleanup
        Object.DestroyImmediate(playerState.gameObject);
    }
}