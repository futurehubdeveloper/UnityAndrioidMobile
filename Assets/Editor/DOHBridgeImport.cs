using System;
using UnityEditor;

// Only the illustrated bridge cast uses this side-on rig and timed motion take.
sealed class DOHBridgeImport : AssetPostprocessor {
    const string Folder = "Assets/Resources/Bridge/";
    void OnPreprocessModel() {
        if (!assetPath.StartsWith(Folder, StringComparison.Ordinal)) return;
        var model = (ModelImporter)assetImporter;
        model.animationType = ModelImporterAnimationType.Legacy;
        model.importAnimation = true;
        model.animationCompression = ModelImporterAnimationCompression.Off;
        model.materialImportMode = ModelImporterMaterialImportMode.None;
        model.optimizeGameObjects = false;
        model.preserveHierarchy = true;
    }
    void OnPreprocessTexture() {
        if (!assetPath.StartsWith(Folder, StringComparison.Ordinal)) return;
        var texture = (TextureImporter)assetImporter;
        texture.npotScale = TextureImporterNPOTScale.None;
        texture.maxTextureSize = 4096;
        texture.alphaIsTransparency = assetPath.EndsWith("/Firewood.png", StringComparison.Ordinal);
        texture.wrapMode = UnityEngine.TextureWrapMode.Clamp;
    }
}
