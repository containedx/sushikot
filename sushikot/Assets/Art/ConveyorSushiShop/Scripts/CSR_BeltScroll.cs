using System.Collections.Generic;
using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>
    /// Scrolls the chain texture of every conveyor belt under this object (material name contains "BeltChain").
    /// Uses a MaterialPropertyBlock, so the material asset itself is never modified.
    /// The belt UV runs along the travel direction: one texture tile = 0.2 m.
    /// </summary>
    [AddComponentMenu("Conveyor Sushi Shop/Belt Scroll")]
    public class CSR_BeltScroll : MonoBehaviour
    {
        [Tooltip("Belt speed in metres per second (set automatically when a Conveyor Loop references this).")]
        public float speed = 0.06f;

        [Tooltip("Flip if the chain moves the wrong way for your layout.")]
        public bool reverse;

        const float TileLength = 0.2f;
        static readonly int MainTexST = Shader.PropertyToID("_MainTex_ST");
        static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");   // URP Lit

        readonly List<(Renderer r, int index, Vector4 st)> belts = new List<(Renderer, int, Vector4)>();
        MaterialPropertyBlock block;
        float offset;

        void Start()
        {
            block = new MaterialPropertyBlock();
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (!mats[i] || !mats[i].name.Contains("BeltChain")) continue;
                    var st = mats[i].HasProperty(BaseMapST) ? mats[i].GetVector(BaseMapST)
                           : mats[i].HasProperty(MainTexST) ? mats[i].GetVector(MainTexST) : new Vector4(1, 1, 0, 0);
                    belts.Add((r, i, st));
                }
            }
        }

        void Update()
        {
            offset = Mathf.Repeat(offset + (reverse ? 1f : -1f) * speed * Time.deltaTime / TileLength, 1f);
            foreach (var (r, index, st) in belts)
            {
                if (!r) continue;
                r.GetPropertyBlock(block, index);
                var v = new Vector4(st.x, st.y, st.z + offset, st.w);
                block.SetVector(MainTexST, v);
                block.SetVector(BaseMapST, v);
                r.SetPropertyBlock(block, index);
            }
        }
    }
}
