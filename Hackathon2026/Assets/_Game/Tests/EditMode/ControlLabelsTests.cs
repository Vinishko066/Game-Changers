using GameChangers.Input;
using NUnit.Framework;

namespace GameChangers.Tests.EditMode
{
    public sealed class ControlLabelsTests
    {
        [Test]
        public void ListHintUsesGamepadButtons()
        {
            Assert.That(ControlLabels.Format("↑/↓ choose    E confirm    Esc back", ControlLayout.Gamepad),
                Is.EqualTo("↑/↓ choose    A confirm    B back"));
        }

        [Test]
        public void DialHintUsesGamepadButtons()
        {
            Assert.That(ControlLabels.Format("Release E to set    Esc abort", ControlLayout.Gamepad),
                Is.EqualTo("Release A to set    B abort"));
        }

        [Test]
        public void KeyAtTheStartOrAfterANewLineIsConverted()
        {
            Assert.That(ControlLabels.Format("E confirm", ControlLayout.Gamepad), Is.EqualTo("A confirm"));
            Assert.That(ControlLabels.Format("Waiting for P2\nEsc cancel", ControlLayout.Gamepad), Is.EqualTo("Waiting for P2\nB cancel"));
            Assert.That(ControlLabels.Format("E: Charge the laptops", ControlLayout.Gamepad), Is.EqualTo("A: Charge the laptops"));
        }

        [Test]
        public void OtherWordsStayUnchanged()
        {
            const string text = "Escape    Enter    Release    Esc / B back    E / A confirm";
            Assert.That(ControlLabels.Format(text, ControlLayout.Gamepad), Is.EqualTo(text));
        }

        [TestCase(ControlLayout.KeyboardLeft, "W/S choose    E confirm    Esc back")]
        [TestCase(ControlLayout.KeyboardRight, "↑/↓ choose    Enter confirm    Backspace back")]
        public void SharedKeyboardNamesOnlyThePlayersOwnKeys(ControlLayout layout, string expected) =>
            Assert.That(ControlLabels.Format("↑/↓ choose    E confirm    Esc back", layout), Is.EqualTo(expected));

        [Test]
        public void LeftSideTypesSequencesWithWasd()
        {
            Assert.That(ControlLabels.Format("Type the keys    Esc back", ControlLayout.KeyboardLeft),
                Is.EqualTo("Type the keys with WASD    Esc back"));
            Assert.That(ControlLabels.Format("Type your arrows    Esc cancel", ControlLayout.KeyboardLeft),
                Is.EqualTo("Type your arrows with WASD    Esc cancel"));
        }

        [Test]
        public void KeyboardTextIsReturnedUnchanged()
        {
            const string text = "↑/↓ choose    E confirm    Esc back";
            Assert.That(ControlLabels.Format(text, ControlLayout.Keyboard), Is.SameAs(text));
            Assert.That(ControlLabels.Format(null, ControlLayout.Gamepad), Is.Null);
            Assert.That(ControlLabels.Format(string.Empty, ControlLayout.Gamepad), Is.Empty);
        }
    }
}
