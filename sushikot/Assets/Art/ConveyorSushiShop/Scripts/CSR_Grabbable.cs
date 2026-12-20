using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>
    /// A small item that can be picked up and put down (food tubs, trays, bottles in the fridges).
    /// It stays still until something moves it: the Rigidbody is kinematic while it sits on a shelf or is held,
    /// and only uses gravity after <see cref="Drop"/>. Call <see cref="Take"/>, <see cref="PlaceAt"/> or <see cref="Drop"/> from your own interaction code.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class CSR_Grabbable : MonoBehaviour
    {
        Rigidbody body;
        Collider[] colliders;

        public bool IsHeld { get; private set; }

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            colliders = GetComponentsInChildren<Collider>();
        }

        void SetColliders(bool on)
        {
            foreach (var c in colliders) c.enabled = on;
        }

        /// <summary>Attaches the item to a holder (for example the camera) at a local position.</summary>
        public void Take(Transform holder, Vector3 localPosition)
        {
            IsHeld = true;
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.None;   // interpolation would hold it in the air instead of following the holder
            SetColliders(false);
            transform.SetParent(holder, false);
            transform.localPosition = localPosition;
            transform.localRotation = Quaternion.identity;
        }

        /// <summary>Puts the item on a surface and leaves it there. Parent it to a drawer so it moves with the drawer, or pass null.</summary>
        public void PlaceAt(Vector3 position, float yaw, Transform parent = null)
        {
            IsHeld = false;
            transform.SetParent(parent, true);
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            body.interpolation = RigidbodyInterpolation.None;
            body.isKinematic = true;
            SetColliders(true);
        }

        /// <summary>Lets go of the item so it falls.</summary>
        public void Drop()
        {
            IsHeld = false;
            transform.SetParent(null, true);
            SetColliders(true);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.isKinematic = false;
            body.WakeUp();
        }
    }
}
