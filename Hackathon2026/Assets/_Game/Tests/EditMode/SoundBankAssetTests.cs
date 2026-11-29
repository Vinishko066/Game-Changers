using GameChangers.Audio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GameChangers.Tests.EditMode
{
    public sealed class SoundBankAssetTests
    {
        [Test]
        public void EveryBankSlotHasAnImportedClipWithTheExpectedSettings()
        {
            const string assetPath = "Assets/_Game/Data/Audio/SoundBank.asset";
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(assetPath);
            Assert.That(bank, Is.Not.Null, assetPath);
            using var data = new SerializedObject(bank);
            var slot = data.GetIterator();
            int clips = 0;
            for (bool next = slot.NextVisible(true); next; next = slot.NextVisible(false))
            {
                if (slot.name == "m_Script") continue;
                if (slot.isArray)
                {
                    Assert.That(slot.arraySize, Is.EqualTo(4), slot.name);
                    bool musicArray = slot.name.StartsWith("music", System.StringComparison.Ordinal);
                    for (int index = 0; index < slot.arraySize; index++)
                    {
                        CheckClip(slot.GetArrayElementAtIndex(index), musicArray);
                        clips++;
                    }
                }
                else
                {
                    CheckClip(slot, slot.name.StartsWith("music", System.StringComparison.Ordinal));
                    clips++;
                }
            }
            Assert.That(clips, Is.EqualTo(31), "25 effects, 2 time-layer loops and 4 TV channels");
        }

        private static void CheckClip(SerializedProperty slot, bool music)
        {
            var clip = slot.objectReferenceValue as AudioClip;
            Assert.That(clip, Is.Not.Null, slot.propertyPath);
            string folder = music ? "Music" : "Sfx";
            string path = AssetDatabase.GetAssetPath(clip);
            Assert.That(path, Does.StartWith($"Assets/_Game/Art/Audio/{folder}/"), slot.propertyPath);
            Assert.That(clip.channels, Is.EqualTo(1), path);
            Assert.That(clip.frequency, Is.EqualTo(44100), path);
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            Assert.That(importer, Is.Not.Null, path);
            var settings = importer.defaultSampleSettings;
            if (music)
            {
                Assert.That(clip.length, Is.InRange(20f, 60f), path);
                Assert.That(settings.loadType, Is.Not.EqualTo(AudioClipLoadType.DecompressOnLoad), path);
                Assert.That(settings.compressionFormat, Is.EqualTo(AudioCompressionFormat.Vorbis), path);
                Assert.That(settings.quality, Is.EqualTo(0.7f).Within(0.01f), path);
                Assert.That(importer.loadInBackground, Is.True, path);
            }
            else
            {
                Assert.That(clip.length, Is.LessThanOrEqualTo(4f), path);
                Assert.That(importer.forceToMono, Is.True, path);
                Assert.That(settings.loadType, Is.EqualTo(AudioClipLoadType.DecompressOnLoad), path);
                Assert.That(settings.compressionFormat,
                    Is.EqualTo(AudioCompressionFormat.PCM).Or.EqualTo(AudioCompressionFormat.ADPCM), path);
            }
        }
    }
}
