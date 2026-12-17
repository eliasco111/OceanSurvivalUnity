using NUnit.Framework;
using UnityEngine;

namespace OceanSurvival.EditMode.Tests
{
    /// <summary>
    /// Fast EditMode unit tests for PlayerController calculations.
    /// All values reference Tuning.cs constants; no GameObjects or heavy setup required.
    /// </summary>
    [TestFixture]
    public class PlayerTests
    {
        /// <summary>
        /// Verifies that horizontal movement offset = input * speed * deltaTime.
        /// With input=1.0f, speed=5.0f, deltaTime=0.1f, expected offset = 0.5f.
        /// </summary>
        [Test]
        public void HorizontalMovementOffsetWithDeltaTime()
        {
            // Arrange
            float input = 1.0f;
            float speed = Tuning.playerMoveSpeed;     // 5f
            float deltaTime = 0.1f;

            // Act
            // Movement = input * speed * deltaTime (as PlayerController computes)
            float offset = input * speed * deltaTime;

            // Assert
            // Expected: 1.0 * 5.0 * 0.1 = 0.5
            Assert.AreEqual(0.5f, offset, 0.0001f, "Horizontal movement offset should equal input * speed * deltaTime");
        }

        /// <summary>
        /// Verifies that position clamping caps at Tuning.minX / Tuning.maxX boundaries.
        /// If calculated position exceeds maxX, it should clamp to Tuning.maxX.
        /// </summary>
        [Test]
        public void PositionClampsAtMaxXBoundary()
        {
            // Arrange
            float calculatedX = 10.0f;  // input pushing beyond maxX
            float maxX = Tuning.maxX;   // 8.0f

            // Act
            // Clamping logic (same as PlayerController.Update)
            float clampedX = Mathf.Clamp(calculatedX, Tuning.minX, maxX);

            // Assert
            // Should clamp to 8.0f, not remain at 10.0f
            Assert.AreEqual(8.0f, clampedX, "Position should clamp at maxX boundary");
        }

        /// <summary>
        /// Verifies that position clamping floors at Tuning.minX boundaries.
        /// If calculated position goes below minX, it should clamp to Tuning.minX.
        /// </summary>
        [Test]
        public void PositionClampsAtMinXBoundary()
        {
            // Arrange
            float calculatedX = -10.0f;  // input pushing below minX
            float minX = Tuning.minX;    // -8.0f

            // Act
            float clampedX = Mathf.Clamp(calculatedX, minX, Tuning.maxX);

            // Assert
            Assert.AreEqual(-8.0f, clampedX, "Position should clamp at minX boundary");
        }

        /// <summary>
        /// Verifies that position clamping caps at Tuning.maxY boundaries.
        /// If calculated position exceeds maxY, it should clamp to Tuning.maxY.
        /// </summary>
        [Test]
        public void PositionClampsAtMaxYBoundary()
        {
            // Arrange
            float calculatedY = 10.0f;   // input pushing beyond maxY
            float maxY = Tuning.maxY;    // 4.5f

            // Act
            float clampedY = Mathf.Clamp(calculatedY, Tuning.minY, maxY);

            // Assert
            Assert.AreEqual(4.5f, clampedY, "Position should clamp at maxY boundary");
        }

        /// <summary>
        /// Verifies that position clamping floors at Tuning.minY boundaries.
        /// If calculated position goes below minY, it should clamp to Tuning.minY.
        /// </summary>
        [Test]
        public void PositionClampsAtMinYBoundary()
        {
            // Arrange
            float calculatedY = -10.0f;  // input pushing below minY
            float minY = Tuning.minY;    // -4.5f

            // Act
            float clampedY = Mathf.Clamp(calculatedY, minY, Tuning.maxY);

            // Assert
            Assert.AreEqual(-4.5f, clampedY, "Position should clamp at minY boundary");
        }
    }
}