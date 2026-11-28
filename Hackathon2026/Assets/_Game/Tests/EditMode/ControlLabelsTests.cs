using GameChangers.Input;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class ControlLabelsTests
    {
        [Test]
        public void ListHintUsesGamepadButtons()
        {
            Assert.That(ControlLabels.Format("↑/↓ choose    E confirm    Esc back", true),
                Is.EqualTo("↑/↓ choose    A confirm    B back"));
        }

        [Test]
        public void DialHintUsesGamepadButtons()
        {
            Assert.That(ControlLabels.Format("Release E to set    Esc abort", true),
                Is.EqualTo("Release A to set    B abort"));
        }

        [Test]
        public void KeyAtTheStartOrAfterANewLineIsConverted()
        {
            Assert.That(ControlLabels.Format("E confirm", true), Is.EqualTo("A confirm"));
            Assert.That(ControlLabels.Format("Waiting for P2\nEsc cancel", true), Is.EqualTo("Waiting for P2\nB cancel"));
            Assert.That(ControlLabels.Format("E: Charge the laptops", true), Is.EqualTo("A: Charge the laptops"));
        }

        [Test]
        public void OtherWordsStayUnchanged()
        {
            const string text = "Escape    Enter    Release    Esc / B back    E / A confirm";
            Assert.That(ControlLabels.Format(text, true), Is.EqualTo(text));
        }

        [Test]
        public void KeyboardTextIsReturnedUnchanged()
        {
            const string text = "↑/↓ choose    E confirm    Esc back";
            Assert.That(ControlLabels.Format(text, false), Is.SameAs(text));
            Assert.That(ControlLabels.Format(null, true), Is.Null);
            Assert.That(ControlLabels.Format(string.Empty, true), Is.Empty);
        }
    }
}
