using System.Linq;
using GameChangers.CameraRig;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameChangers.Tests.EditMode
{
    public sealed class CoopFoundationTests
    {
        [Test]
        public void SharedCameraCentersAndClampsThePair()
        {
            var room = new Rect(-8.8f, -5.5f, 17.6f, 11f);
            Assert.That(SharedCameraMath.Midpoint(new Vector2(-3, 1), new Vector2(5, 3)), Is.EqualTo(new Vector2(1, 2)));
            Assert.That(SharedCameraMath.ClampCenter(new Vector2(10, 9), room, new Vector2(8, 5)),
                Is.EqualTo(new Vector2(0.8f, 0.5f)).Using(Vector2Comparer));
            Assert.That(SharedCameraMath.ClampCenter(Vector2.one, room, new Vector2(10, 6)), Is.EqualTo(Vector2.zero));
        }

        private static readonly System.Collections.Generic.IEqualityComparer<Vector2> Vector2Comparer =
            new UnityEngine.TestTools.Utils.Vector2EqualityComparer(0.0001f);

        [TestCase(false, false, 0)]
        [TestCase(true, false, 1)]
        [TestCase(false, true, 1)]
        [TestCase(true, true, 2)]
        public void DoorCountsBothPlayers(bool first, bool second, int count) =>
            Assert.That(DoorPresence.Count(first, second), Is.EqualTo(count));

        [TestCase(GameFlowState.Explore, true, false, InputMode.UI)]
        [TestCase(GameFlowState.Explore, false, false, InputMode.Gameplay)]
        [TestCase(GameFlowState.ConfirmSubmit, false, true, InputMode.UI)]
        [TestCase(GameFlowState.ConfirmSubmit, false, false, InputMode.None)]
        [TestCase(GameFlowState.Ending, false, true, InputMode.UI)]
        [TestCase(GameFlowState.Traveling, true, true, InputMode.None)]
        public void InputModeFollowsOwnership(GameFlowState state, bool popup, bool dialog, InputMode mode) =>
            Assert.That(PlayerInputPolicy.ModeFor(state, popup, dialog), Is.EqualTo(mode));

        [TestCase("Player/Move", "<Gamepad>/leftStick")]
        [TestCase("Player/Move", "<Gamepad>/dpad")]
        [TestCase("Player/Interact", "<Gamepad>/buttonSouth")]
        [TestCase("UI/Navigate", "<Gamepad>/leftStick")]
        [TestCase("UI/Navigate", "<Gamepad>/dpad")]
        [TestCase("UI/Submit", "<Gamepad>/buttonSouth")]
        [TestCase("UI/Cancel", "<Gamepad>/buttonEast")]
        public void GameControlsHasGamepadBindings(string action, string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Game/Input/GameControls.inputactions");
            Assert.That(asset.controlSchemes.Select(scheme => scheme.name), Is.EquivalentTo(System.Enum.GetNames(typeof(ControlLayout))));
            Assert.That(asset.FindAction(action, true).bindings.Any(binding =>
                binding.path == path && binding.groups == "Gamepad"), Is.True);
            Assert.That(asset.FindActionMap("Debug", true).bindings.All(binding => !binding.groups.Contains("Gamepad")), Is.True);
        }

        [TestCase("Player/Move")]
        [TestCase("Player/Interact")]
        [TestCase("UI/Navigate")]
        [TestCase("UI/Submit")]
        [TestCase("UI/Cancel")]
        public void KeyboardSidesCoverEveryActionWithoutSharingAKey(string action)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Game/Input/GameControls.inputactions");
            string[] Keys(string group) => asset.FindAction(action, true).bindings
                .Where(binding => !binding.isComposite && binding.groups.Split(';').Contains(group))
                .Select(binding => binding.path).ToArray();
            var left = Keys("KeyboardLeft");
            var right = Keys("KeyboardRight");
            Assert.That(left, Is.Not.Empty);
            Assert.That(right, Is.Not.Empty);
            Assert.That(left.Intersect(right), Is.Empty);
        }
    }
}
