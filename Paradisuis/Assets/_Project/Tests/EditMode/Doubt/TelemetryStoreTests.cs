using NUnit.Framework;

namespace Paradisius.Doubt.Tests
{
    /// <summary>
    /// Edit-mode tests for floor-scoped telemetry.
    /// </summary>
    public class TelemetryStoreTests
    {
        [Test]
        public void CompletedFloorCountsOnlyItsOwnDeaths()
        {
            var store = new TelemetryStore();
            store.RecordDeath("saw");
            store.CompleteFloor("floor-1", 30f);

            store.RecordDeath("saw");
            store.RecordDeath("spikes");
            FloorRecord secondFloor = store.CompleteFloor("floor-2", 45f);

            Assert.That(secondFloor.FailCount, Is.EqualTo(2));
            Assert.That(store.Obstacles["saw"].DeathCount, Is.EqualTo(2));
        }

        [Test]
        public void CompletedFloorRecordsHighestTierAndResetsIt()
        {
            var store = new TelemetryStore();
            store.RecordDoubtTier(DoubtTier.Assertive);
            store.RecordDoubtTier(DoubtTier.Begging);
            FloorRecord firstFloor = store.CompleteFloor("floor-1", 30f);

            store.RecordDoubtTier(DoubtTier.Protective);
            FloorRecord secondFloor = store.CompleteFloor("floor-2", 45f);

            Assert.That(firstFloor.TierReached, Is.EqualTo(DoubtTier.Begging));
            Assert.That(secondFloor.TierReached, Is.EqualTo(DoubtTier.Protective));
        }
    }
}
