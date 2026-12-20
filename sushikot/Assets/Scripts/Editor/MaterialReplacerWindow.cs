using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sushikot.EditorTools
{
    /// <summary>
    /// Swaps one material for another on every renderer in the open scenes,
    /// optionally only under objects whose name contains a filter (e.g. "Booth").
    /// Changes are saved in the scene (prefab overrides), with Undo support.
    /// </summary>
    public class MaterialReplacerWindow : EditorWindow
    {
        [SerializeField] private Material from;
        [SerializeField] private Material to;
        [SerializeField] private string nameFilter = "";

        [MenuItem("Tools/Sushikot/Material Replacer")]
        private static void Open() => GetWindow<MaterialReplacerWindow>("Material Replacer");

        private void OnGUI()
        {
            from = (Material)EditorGUILayout.ObjectField("Replace", from, typeof(Material), false);
            to = (Material)EditorGUILayout.ObjectField("With", to, typeof(Material), false);
            nameFilter = EditorGUILayout.TextField(
                new GUIContent("Only under objects named", "Leave empty for the whole scene. Case-insensitive, checks the object and all its parents."),
                nameFilter);

            using (new EditorGUI.DisabledScope(from == null || to == null || from == to))
            {
                if (GUILayout.Button("Replace in open scenes"))
                    Replace();
            }
        }

        private void Replace()
        {
            int changed = 0;

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded) continue;

                foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (!MatchesFilter(renderer.transform)) continue;
                    if (ReplaceOn(renderer)) changed++;
                }

                if (changed > 0) EditorSceneManager.MarkSceneDirty(scene);
            }

            Debug.Log($"Material Replacer: '{from.name}' → '{to.name}' on {changed} renderer(s).");
        }

        private bool MatchesFilter(Transform t)
        {
            if (string.IsNullOrEmpty(nameFilter)) return true;

            for (; t != null; t = t.parent)
                if (t.name.IndexOf(nameFilter, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;

            return false;
        }

        private bool ReplaceOn(Renderer renderer)
        {
            Material[] materials = renderer.sharedMaterials;
            bool found = false;

            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != from) continue;
                materials[i] = to;
                found = true;
            }

            if (!found) return false;

            Undo.RecordObject(renderer, "Replace Material");
            renderer.sharedMaterials = materials;
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            return true;
        }
    }
}
