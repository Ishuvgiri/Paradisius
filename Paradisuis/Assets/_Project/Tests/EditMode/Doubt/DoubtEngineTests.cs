using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Paradisius.Doubt.Tests
{
    /// <summary>
    /// Edit-mode tests for Doubt engine state publication.
    /// </summary>
    public class DoubtEngineTests
    {
        private GameObject gameObject;
        private DoubtEngine engine;
        private List<DoubtState> publishedStates;
        private FloorRecord publishedFloorSummary;
        private string publishedLine;
        private LineKind? publishedLineKind;

        [SetUp]
        public void SetUp()
        {
            publishedStates = new List<DoubtState>();
            publishedLine = null;
            publishedLineKind = null;
            DoubtEngine.OnLinePlayed += CaptureLine;
            DoubtEngine.OnDoubtStateChanged += CaptureState;
            DoubtEngine.OnFloorSummaryRecorded += CaptureFloorSummary;
            gameObject = new GameObject("DoubtEngineTests");
            engine = gameObject.AddComponent<DoubtEngine>();
            DialogueSelector selector = gameObject.AddComponent<DialogueSelector>();
            var serializedEngine = new SerializedObject(engine);
            serializedEngine.FindProperty("dialogueSelector").objectReferenceValue = selector;
            serializedEngine.ApplyModifiedProperties();
        }

        [TearDown]
        public void TearDown()
        {
            DoubtEngine.OnLinePlayed -= CaptureLine;
            DoubtEngine.OnDoubtStateChanged -= CaptureState;
            DoubtEngine.OnFloorSummaryRecorded -= CaptureFloorSummary;
            Object.DestroyImmediate(gameObject);
        }

        [Test]
        public void RetryPublishesScoredStateForObstacle()
        {
            engine.OnPlayerDied("saw");
            engine.OnPlayerRetried("saw", 0.5f);

            Assert.That(publishedStates, Has.Count.EqualTo(1));
            DoubtState state = publishedStates[0];
            Assert.That(state.ObstacleId, Is.EqualTo("saw"));
            Assert.That(state.RawScore, Is.EqualTo(2.68f).Within(0.0001f));
            Assert.That(state.RoundedScore, Is.EqualTo(3));
            Assert.That(state.Tier, Is.EqualTo(DoubtTier.Assertive));
            Assert.That(state.IsExtremeMashing, Is.True);
        }

        [Test]
        public void DeathCountIsTrackedPerObstacle()
        {
            engine.OnPlayerDied("saw");
            engine.OnPlayerRetried("spikes", 0.5f);
            engine.OnPlayerRetried("saw", 0.5f);

            Assert.That(publishedStates, Has.Count.EqualTo(2));
            Assert.That(publishedStates[0].RoundedScore, Is.EqualTo(2));
            Assert.That(publishedStates[0].Tier, Is.EqualTo(DoubtTier.Protective));
            Assert.That(publishedStates[1].RoundedScore, Is.EqualTo(3));
            Assert.That(publishedStates[1].Tier, Is.EqualTo(DoubtTier.Assertive));
        }

        [Test]
        public void FloorCompletionPublishesRecordedSummary()
        {
            engine.OnPlayerDied("saw");
            engine.OnPlayerRetried("saw", 0.5f);

            engine.OnFloorCompleted("floor-1", 42f);

            Assert.That(publishedFloorSummary, Is.Not.Null);
            Assert.That(publishedFloorSummary.FloorId, Is.EqualTo("floor-1"));
            Assert.That(publishedFloorSummary.FailCount, Is.EqualTo(1));
            Assert.That(publishedFloorSummary.TierReached, Is.EqualTo(DoubtTier.Assertive));
            Assert.That(publishedFloorSummary.CompletionTime, Is.EqualTo(42f));
        }

        /// <summary>
        /// Verifies a tier cap lowers a score that would otherwise reach Begging.
        /// </summary>
        [Test]
        public void ProtectiveTierCapLimitsHighScore()
        {
            engine.SetTierCap(DoubtTier.Protective);
            RecordManyDeaths("saw", 8);

            engine.OnPlayerRetried("saw", 10f);

            Assert.That(publishedStates[0].RoundedScore, Is.GreaterThan(6));
            Assert.That(publishedStates[0].Tier, Is.EqualTo(DoubtTier.Protective));
        }

        /// <summary>
        /// Verifies a null tier cap preserves the uncapped result.
        /// </summary>
        [Test]
        public void NullTierCapDoesNotChangeComputedTier()
        {
            engine.SetTierCap(null);
            RecordManyDeaths("saw", 8);

            engine.OnPlayerRetried("saw", 10f);

            Assert.That(publishedStates[0].Tier, Is.EqualTo(DoubtTier.Begging));
        }

        /// <summary>
        /// Verifies a level-specific success pool publishes Praise line metadata.
        /// </summary>
        [Test]
        public void SetSuccessPoolPublishesPraiseLineKind()
        {
            DialoguePool praisePool = ScriptableObject.CreateInstance<DialoguePool>();
            SetPoolLines(praisePool, "test praise");

            try
            {
                engine.SetSuccessPool(praisePool);
                engine.OnObstacleCleared("walk", 1f);

                Assert.That(publishedLine, Is.EqualTo("test praise"));
                Assert.That(publishedLineKind, Is.EqualTo(LineKind.Praise));
            }
            finally
            {
                Object.DestroyImmediate(praisePool);
            }
        }

        private void RecordManyDeaths(string obstacleId, int count)
        {
            for (int index = 0; index < count; index++)
            {
                engine.OnPlayerDied(obstacleId);
            }
        }

        private static void SetPoolLines(DialoguePool pool, params string[] lines)
        {
            var serializedPool = new SerializedObject(pool);
            SerializedProperty serializedLines = serializedPool.FindProperty("lines");
            serializedLines.arraySize = lines.Length;
            for (int index = 0; index < lines.Length; index++)
            {
                serializedLines.GetArrayElementAtIndex(index).stringValue = lines[index];
            }

            serializedPool.ApplyModifiedProperties();
        }

        private void CaptureLine(string line, LineKind lineKind)
        {
            publishedLine = line;
            publishedLineKind = lineKind;
        }

        private void CaptureState(DoubtState state)
        {
            publishedStates.Add(state);
        }

        private void CaptureFloorSummary(FloorRecord floor)
        {
            publishedFloorSummary = floor;
        }
    }
}
