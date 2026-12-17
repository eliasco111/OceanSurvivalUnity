using NUnit.Framework;
using UnityEngine;

namespace OceanSurvival.EditMode.Tests
{
    /// <summary>
    /// Smoke tests for the Tuning class - verifies that all constants have valid values.
    /// </summary>
    [TestFixture]
    public class SmokeTests
    {
        /// <summary>
        /// Verifies that the initial lives constant is set to 3.
        /// </summary>
        [Test]
        public void InitialLivesIsThree()
        {
            Assert.AreEqual(3, Tuning.initialLives);
        }

        /// <summary>
        /// Verifies that the player move speed is positive.
        /// </summary>
        [Test]
        public void PlayerMoveSpeedIsPositive()
        {
            Assert.IsTrue(Tuning.playerMoveSpeed > 0);
        }

        /// <summary>
        /// Verifies that the enemy move speed is positive.
        /// </summary>
        [Test]
        public void EnemyMoveSpeedIsPositive()
        {
            Assert.IsTrue(Tuning.enemyMoveSpeed > 0);
        }

        /// <summary>
        /// Verifies that the shoot cooldown is positive.
        /// </summary>
        [Test]
        public void ShootCooldownIsPositive()
        {
            Assert.IsTrue(Tuning.shootCooldown > 0);
        }
    }
}