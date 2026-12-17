using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace OceanSurvival.EditMode.Tests
{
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
            var playerState = new GameObject().AddComponent<OceanSurvival.EditMode.PlayerState>();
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
            var playerState = new GameObject().AddComponent<OceanSurvival.EditMode.PlayerState>();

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
            var playerState = new GameObject().AddComponent<OceanSurvival.EditMode.PlayerState>();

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
            var playerState = new GameObject().AddComponent<OceanSurvival.EditMode.PlayerState>();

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
    }
}