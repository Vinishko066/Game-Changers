using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class SmokeTests
    {
        [Test]
        public void GameEventsBelongsToRuntimeAssembly()
        {
            Assert.That(typeof(GameChangers.Core.GameEvents).Assembly.GetName().Name,
                Is.EqualTo("GameChangers.Runtime"));
        }
    }
}
