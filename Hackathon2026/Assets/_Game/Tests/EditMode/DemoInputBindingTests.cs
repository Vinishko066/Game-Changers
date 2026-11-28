using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace GameChangers.Tests.EditMode
{
    public sealed class DemoInputBindingTests
    {
        private const string ControlsPath = "Assets/_Game/Input/GameControls.inputactions";

        [TestCase("<Keyboard>/escape")]
        [TestCase("<Gamepad>/start")]
        public void QuitHoldIsBound(string path)
        {
            var action = Action("System/QuitHold");
            Assert.That(action.bindings.Any(binding => binding.path == path), Is.True, path);
        }

        [Test]
        public void ResetComboNeedsCtrlShiftAndF9()
        {
            var action = Action("System/ResetProgressCombo");
            var bindings = action.bindings.ToArray();
            Assert.That(bindings.Any(binding => binding.isComposite && binding.path == "TwoModifiers"), Is.True);
            Assert.That(bindings.Where(binding => binding.isPartOfComposite).Select(binding => binding.path),
                Is.EquivalentTo(new[] { "<Keyboard>/ctrl", "<Keyboard>/shift", "<Keyboard>/f9" }));
        }

        private static InputAction Action(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath);
            Assert.That(asset, Is.Not.Null);
            var action = asset.FindAction(path);
            Assert.That(action, Is.Not.Null, path);
            return action;
        }
    }
}
