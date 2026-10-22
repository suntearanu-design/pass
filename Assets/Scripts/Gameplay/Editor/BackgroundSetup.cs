using UnityEditor;
using UnityEngine;

namespace MasakMasak.Gameplay.Editor
{
    public static class BackgroundSetup
    {
        [MenuItem("MasakMasak/Setup Gameplay Background")]
        private static void Setup()
        {
            var go = new GameObject("Background");
            go.AddComponent<Background>();
            Selection.activeObject = go;
            Debug.Log("[BackgroundSetup] Background GameObject created. Assign a sprite in Inspector or place an image at Assets/Resources/Backgrounds/background");
        }
    }
}
