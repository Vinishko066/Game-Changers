using System;
using System.Linq;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Model;
using GameChangers.TimeTravel;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.EditMode
{
    public sealed class RecordsAndNapsTests
    {
        [Test]
        public void TwoNapsReachTheFutureAndTheWayBackIsAlwaysFree()
        {
            var naps = new NapBudget(2);
            Assert.That(naps.Left, Is.EqualTo(2));
            Assert.That(naps.TrySpend(TimeLayer.Now), Is.True);
            Assert.That(naps.TrySpend(TimeLayer.Future), Is.True);
            Assert.That(naps.TrySpend(TimeLayer.Now), Is.True);
            Assert.That(naps.Left, Is.Zero);
            Assert.That(naps.TrySpend(TimeLayer.Future), Is.True, "Waking up is never blocked.");
            Assert.That(naps.CanTravelFrom(TimeLayer.Now), Is.False);
            Assert.That(naps.TrySpend(TimeLayer.Now), Is.False);
            Assert.That(naps.Used, Is.EqualTo(2));
        }

        [Test]
        public void ZeroNapsMeansNoLimit()
        {
            var naps = new NapBudget(0);
            for (int trip = 0; trip < 10; trip++)
                Assert.That(naps.TrySpend(TimeLayer.Now), Is.True);
            Assert.That(naps.IsLimited, Is.False);
        }

        [Test]
        public void TheClockRunsDuringPlayAndStopsOnTheIntroAndTheEnding()
        {
            var clock = new RunClock();
            clock.Tick(GameFlowState.Intro, 5f);
            clock.Tick(GameFlowState.Explore, 1f);
            clock.Tick(GameFlowState.Popup, 2f);
            clock.Tick(GameFlowState.Traveling, 0.5f);
            clock.Tick(GameFlowState.ConfirmSubmit, 0.5f);
            clock.Tick(GameFlowState.Ending, 30f);
            clock.Tick(GameFlowState.Explore, -1f);
            Assert.That(clock.Seconds, Is.EqualTo(4f).Within(1e-4f));
        }

        [TestCase(0f, "0:00")]
        [TestCase(9.99f, "0:09")]
        [TestCase(61.9f, "1:01")]
        [TestCase(600f, "10:00")]
        [TestCase(-3f, "0:00")]
        public void TimesReadAsMinutesAndSeconds(float seconds, string expected) =>
            Assert.That(RunTime.Format(seconds), Is.EqualTo(expected));

        [Test]
        public void TheEndingLineCelebratesRecords()
        {
            Assert.That(RunTime.EndingLine(222f, null, true), Does.Contain("Submitted in 3:42").And.Contain("First record"));
            Assert.That(RunTime.EndingLine(161f, 222f, true), Does.Contain("2:41").And.Contain("New hackathon record"));
            Assert.That(RunTime.EndingLine(300f, 161f, false), Does.Contain("5:00").And.Contain("Record 2:41"));
            Assert.That(RunTime.GalleryLine(null), Is.EqualTo("Found"));
            Assert.That(RunTime.GalleryLine(125f), Does.Contain("2:05"));
        }

        [Test]
        public void OnlyAFasterRunReplacesTheRecordAndResetClearsIt()
        {
            var ending = EndingDefinition.CreateForTests("test_record_" + Guid.NewGuid().ToString("N"),
                Array.Empty<ConsequenceDefinition>(), Array.Empty<ConsequenceDefinition>());
            try
            {
                Assert.That(EndingProgress.BestSeconds(ending), Is.Null);
                Assert.That(EndingProgress.RecordTime(ending, 200f), Is.True);
                Assert.That(EndingProgress.RecordTime(ending, 250f), Is.False);
                Assert.That(EndingProgress.RecordTime(ending, 0f), Is.False);
                Assert.That(EndingProgress.BestSeconds(ending), Is.EqualTo(200f));
                Assert.That(EndingProgress.RecordTime(ending, 150f), Is.True);
                Assert.That(EndingProgress.BestSeconds(ending), Is.EqualTo(150f));

                EndingProgress.MarkFound(ending);
                EndingProgress.ResetAll(new[] { ending });
                Assert.That(EndingProgress.IsFound(ending), Is.False);
                Assert.That(EndingProgress.BestSeconds(ending), Is.Null);
            }
            finally
            {
                EndingProgress.ResetAll(new[] { ending });
                Object.DestroyImmediate(ending);
            }
        }

        [Test]
        public void EveryEndingHasAGalleryRiddle()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Game/Data/GameConfig.asset");
            Assert.That(config.AllEndings.Count(), Is.EqualTo(6));
            foreach (var ending in config.AllEndings)
                Assert.That(ending.GalleryHint, Is.Not.Null.And.Not.Empty, ending.name);
            Assert.That(config.AllEndings.Select(ending => ending.GalleryHint).Distinct().Count(), Is.EqualTo(6));
        }
    }
}
