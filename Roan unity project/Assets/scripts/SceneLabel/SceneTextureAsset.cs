using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Texture Switcher", menuName = "Scene Switcher/Texture Asset")]
public sealed class SceneTextureAsset : ScriptableObject
{
    [Serializable]
    public sealed class TextureEntry
    {
        public Texture2D texture;

        public enum TextureSize
        {
            [InspectorName("32")]
            _32 = 32,
            [InspectorName("64")]
            _64 = 64,
            [InspectorName("128")]
            _128 = 128,
            [InspectorName("256")]
            _256 = 256,
            [InspectorName("512")]
            _512 = 512,
            [InspectorName("1024")]
            _1024 = 1024,
            [InspectorName("2048")]
            _2048 = 2048,
            [InspectorName("4096")]
            _4096 = 4096,
            [InspectorName("8192")]
            _8192 = 8192,
            [InspectorName("16384")]
            _16384 = 16384
        }

        public enum TextureCompression
        {
            None,
            LowQuality,
            NormalQuality,
            HighQuality
        }

        public TextureSize maxSize = TextureSize._4096;
        public TextureCompression compression = TextureCompression.NormalQuality;
    }

    [SerializeField] private TextureEntry[] textures = Array.Empty<TextureEntry>();

    public TextureEntry[] Textures => textures;
}
