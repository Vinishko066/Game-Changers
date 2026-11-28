using System;
using System.Collections.Generic;
using GameChangers.Endings;
using GameChangers.Model;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.EditMode
{
    public sealed class EndingEvaluatorTests
    {
        private readonly List<Object> assets = new List<Object>();
        private ConsequenceDefinition charged;
        private ConsequenceDefinition fire;
        private ConsequenceDefinition finished;
        private TaskDefinition chargeTask;
        private TaskDefinition finishTask;
        private Run run;
        private EndingDefinition fallback;

        [SetUp]
        public void SetUp()
        {
            charged = Keep(ConsequenceDefinition.CreateForTests("charged"));
            fire = Keep(ConsequenceDefinition.CreateForTests("fire"));
            finished = Keep(ConsequenceDefinition.CreateForTests("finished"));
            chargeTask = Keep(TaskDefinition.CreateForTests("charge", charged, fire, false));
            finishTask = Keep(TaskDefinition.CreateForTests("finish", finished, fire, false));
            var tasks = new[] { chargeTask, finishTask };
            run = new Run(RunSetup.Create(tasks, 42), tasks);
            fallback = MakeEnding("fallback");
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = assets.Count - 1; i >= 0; i--)
                Object.DestroyImmediate(assets[i]);

            assets.Clear();
        }

        [Test]
        public void EmptyRulesMatchWithOrWithoutChoices()
        {
            Assert.That(EndingEvaluator.Matches(run, fallback), Is.True);
            run.SetChoice(chargeTask, 1);
            Assert.That(EndingEvaluator.Matches(run, fallback), Is.True);
        }

        [Test]
        public void RequiresEveryRequiredConsequence()
        {
            var win = MakeEnding("win", new[] { charged, finished });
            Assert.That(EndingEvaluator.Matches(run, win), Is.False);

            run.SetChoice(chargeTask, 0);
            Assert.That(EndingEvaluator.Matches(run, win), Is.False);

            run.SetChoice(finishTask, 0);
            Assert.That(EndingEvaluator.Matches(run, win), Is.True);
        }

        [Test]
        public void AnyForbiddenConsequenceBlocksAMatch()
        {
            var win = MakeEnding("win", new[] { charged }, new[] { fire, finished });
            run.SetChoice(chargeTask, 0);
            Assert.That(EndingEvaluator.Matches(run, win), Is.True);

            run.SetChoice(finishTask, 1);
            Assert.That(EndingEvaluator.Matches(run, win), Is.False);

            run.SetChoice(finishTask, 0);
            Assert.That(EndingEvaluator.Matches(run, win), Is.False);
        }

        [Test]
        public void FirstMatchingEndingInPriorityOrderWins()
        {
            var first = MakeEnding("first", new[] { charged });
            var second = MakeEnding("second");
            run.SetChoice(chargeTask, 0);
            Assert.That(EndingEvaluator.Evaluate(run, new[] { first, second }, fallback), Is.SameAs(first));
            Assert.That(EndingEvaluator.Evaluate(run, new[] { second, first }, fallback), Is.SameAs(second));
        }

        [Test]
        public void NoMatchReturnsFallback()
        {
            var win = MakeEnding("win", new[] { charged });
            run.SetChoice(chargeTask, 1);
            Assert.That(EndingEvaluator.Evaluate(run, new[] { win }, fallback), Is.SameAs(fallback));
        }

        [Test]
        public void EvaluateRejectsNullArguments()
        {
            var ordered = Array.Empty<EndingDefinition>();
            Assert.That(Assert.Throws<ArgumentNullException>(() => EndingEvaluator.Evaluate(null, ordered, fallback)).ParamName,
                Is.EqualTo("run"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => EndingEvaluator.Evaluate(run, null, fallback)).ParamName,
                Is.EqualTo("ordered"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => EndingEvaluator.Evaluate(run, ordered, null)).ParamName,
                Is.EqualTo("fallback"));
        }

        private EndingDefinition MakeEnding(string id, ConsequenceDefinition[] required = null,
            ConsequenceDefinition[] forbidden = null) =>
            Keep(EndingDefinition.CreateForTests(id, required ?? Array.Empty<ConsequenceDefinition>(),
                forbidden ?? Array.Empty<ConsequenceDefinition>()));

        private T Keep<T>(T asset) where T : Object
        {
            assets.Add(asset);
            return asset;
        }
    }
}
