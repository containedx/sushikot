using System.Collections.Generic;
using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>Automatic door: opens its parts while the main camera is within <see cref="radius"/> of this object, closes them afterwards.</summary>
    public class CSR_AutoDoor : MonoBehaviour
    {
        public List<CSR_Openable> parts = new List<CSR_Openable>();
        public float radius = 2.4f;
        bool open;

        void Update()
        {
            var cam = Camera.main;
            if (!cam) return;
            var d = cam.transform.position - transform.position;
            d.y = 0f;
            bool near = d.magnitude < radius;
            if (near == open) return;
            open = near;
            foreach (var p in parts)
            {
                if (!p) continue;
                if (open) p.Open(); else p.Close();
            }
        }
    }
}
