using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Sushikot.Utils
{
    /// <summary>
    /// Hides this object in the Scene view while editing (e.g. the ceiling, to see the room from above).
    /// It stays fully visible in the game - only the editor's Scene view is affected, nothing is saved in the scene.
    /// Show it again any time with the eye icon in the Hierarchy.
    /// </summary>
    [ExecuteAlways]
    public class HideInSceneView : MonoBehaviour
    {
#if UNITY_EDITOR
        private void OnEnable()
        {
            if (Application.isPlaying) return;
            EditorApplication.delayCall += Hide;
        }

        private void Hide()
        {
            if (this != null) SceneVisibilityManager.instance.Hide(gameObject, true);
        }
#endif
    }
}
