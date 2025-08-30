using NUnit.Framework;
using Sumners.DiceRoller.Infrastructure.Randomness;
using System.Collections.Generic;
using System.Linq;

namespace Sumners.DiceRoller.IntegrationTests.Infrastructure.Randomness
{
    [TestFixture]
    public class SecureRandomGeneratorTests
    {
        private SecureRandomGenerator _generator;

        [SetUp]
        public void Setup()
        {
            _generator = new SecureRandomGenerator();
        }

        [Test]
        public void Next_WhenCalled_ReturnsNumberWithinSpecifiedRange()
        {
            // Arrange
            const int minValue = 1;
            const int maxValue = 7;

            // Act
            var results = new List<int>();
            for (int i = 0; i < 1000; i++)
            {
                results.Add(_generator.Next(minValue, maxValue));
            }

            // Assert
            Assert.That(results, Is.All.GreaterThanOrEqualTo(minValue));
            Assert.That(results, Is.All.LessThan(maxValue));
        }

        [Test]
        public void Next_WhenCalledManyTimes_HasReasonableDistribution()
        {
            // Arrange
            const int minValue = 1;
            const int maxValue = 7;
            const int iterations = 10000;
            var counts = new Dictionary<int, int>();

            // Act
            for (int i = 0; i < iterations; i++)
            {
                var result = _generator.Next(minValue, maxValue);
                if (!counts.ContainsKey(result))
                    counts[result] = 0;
                counts[result]++;
            }

            // Assert
            // Expected frequency for perfectly uniform distribution
            double expectedFrequency = iterations / (maxValue - minValue);
            // Allow 20% deviation from expected frequency
            double allowedDeviation = expectedFrequency * 0.2;

            foreach (var count in counts.Values)
            {
                Assert.That(count, Is.InRange(
                    expectedFrequency - allowedDeviation,
                    expectedFrequency + allowedDeviation));
            }
        }

        [Test]
        public void Next_WithLargeRange_GeneratesNumbersAcrossEntireRange()
        {
            // Arrange
            const int minValue = int.MinValue / 2;
            const int maxValue = int.MaxValue / 2;
            const int sampleSize = 10000;
            const int buckets = 10;

            // Act
            var results = new List<int>();
            for (int i = 0; i < sampleSize; i++)
            {
                results.Add(_generator.Next(minValue, maxValue));
            }

            // Calculate range coverage using buckets
            long range = (long)maxValue - minValue;
            long bucketSize = range / buckets;
            var bucketCounts = new int[buckets];

            foreach (var result in results)
            {
                int bucketIndex = (int)(((long)result - minValue) / bucketSize);
                if (bucketIndex == buckets) bucketIndex--; // Handle edge case
                bucketCounts[bucketIndex]++;
            }

            // Assert
            // Verify that all buckets have at least some values
            Assert.That(bucketCounts, Is.All.GreaterThan(0));
        }

        [Test]
        public void Next_WithInvalidRange_ThrowsArgumentException()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _generator.Next(10, 5));
            Assert.Throws<ArgumentException>(() => _generator.Next(5, 5));
        }

        [Test]
        public void Next_WithMinimumRange_GeneratesValidNumbers()
        {
            // Arrange
            const int minValue = 0;
            const int maxValue = 1;

            // Act
            var result = _generator.Next(minValue, maxValue);

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void Next_WithFullIntegerRange_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => 
            {
                var result = _generator.Next(int.MinValue, int.MaxValue);
                Assert.That(result, Is.GreaterThanOrEqualTo(int.MinValue));
                Assert.That(result, Is.LessThan(int.MaxValue));
            });
        }
    }
}