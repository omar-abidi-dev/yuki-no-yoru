using UnityEditor;
using UnityEngine;

/// Room pictures: full size, no mipmaps, good phone compression.
public class RoomPictureImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("/Rooms/")) return;
        var t = (TextureImporter)assetImporter;
        t.npotScale = TextureImporterNPOTScale.None;
        t.mipmapEnabled = false;
        t.maxTextureSize = 4096;
        t.wrapMode = TextureWrapMode.Clamp;
        t.alphaIsTransparency = true;
        // Full-screen room pictures take the smallest good format; the town and small things keep more detail.
        t.GetSourceTextureWidthAndHeight(out int w, out int h);
        bool room = w * h > 1500000 && !assetPath.Contains("/tw_");
        t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "iPhone", overridden = true, maxTextureSize = 4096, format = room ? TextureImporterFormat.ASTC_8x8 : TextureImporterFormat.ASTC_6x6 });
    }
}
