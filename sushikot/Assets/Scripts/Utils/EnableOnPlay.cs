using UnityEngine;

namespace Sushikot.Utils
{
    /// <summary>
    /// Turns the given objects on when the game starts, so they can stay disabled
    /// in the editor (e.g. the ceiling, to see the room from above).
    /// Put this on an object that is ACTIVE in the scene: a disabled object never runs its own scripts.
    /// </summary>
    public class EnableOnPlay : MonoBehaviour
    {
        [SerializeField] private GameObject[] targets;

        private void Awake()
        {
            foreach (GameObject target in targets)
                if (target != null) target.SetActive(true);
        }
    }
}
