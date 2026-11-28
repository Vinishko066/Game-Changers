using GameChangers.Tasks;
using GameChangers.Tasks.Popups;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.Tests.EditMode
{
    public sealed class PopupBackdropAssetTests
    {
        private const string PopupFolder = "Assets/_Game/Prefabs/Popups";

        [Test]
        public void EveryDimmedPopupExposesItsBackdropForTheCoopLayout()
        {
            int checkedPopups = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { PopupFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var popup = root.GetComponent<TaskPopupBase>();
                if (!popup || popup is CoopHelperPopup)
                    continue;

                checkedPopups++;
                using var data = new SerializedObject(popup);
                var backdrop = (GameObject)data.FindProperty("backdrop").objectReferenceValue;
                Assert.That(backdrop, Is.Not.Null, path);
                Assert.That(backdrop.transform.parent, Is.EqualTo(root.transform), path);
                var rect = (RectTransform)backdrop.transform;
                Assert.That(rect.anchorMin, Is.EqualTo(Vector2.zero), path);
                Assert.That(rect.anchorMax, Is.EqualTo(Vector2.one), path);
                Assert.That(backdrop.GetComponent<Image>(), Is.Not.Null, path);
            }
            Assert.That(checkedPopups, Is.GreaterThanOrEqualTo(8));
        }
    }
}
