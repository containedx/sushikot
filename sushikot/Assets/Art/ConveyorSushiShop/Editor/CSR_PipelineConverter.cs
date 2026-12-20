// Conveyor Sushi Shop – material converter (Built-in Standard <-> URP Lit)
// Menu: Tools > Conveyor Sushi Shop > Convert Materials to URP / Convert Materials to Built-in
// Only touches the materials inside Assets/ConveyorSushiShop/Materials and the bundled Assets/ConveyorSushiShop/SushiCollection/Materials.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BluePudding.ConveyorSushiShop.EditorTools
{
    public static class CSR_PipelineConverter
    {
        static readonly string[] MaterialFolders = { "Assets/ConveyorSushiShop/Materials", "Assets/ConveyorSushiShop/SushiCollection/Materials" };
        const string UrpLit = "Universal Render Pipeline/Lit";

        [MenuItem("Tools/Conveyor Sushi Shop/Convert Materials to URP")]
        public static void ToURP()
        {
            var lit = Shader.Find(UrpLit);
            if (!lit)
            {
                EditorUtility.DisplayDialog("Conveyor Sushi Shop", "URP is not installed in this project (shader \"" + UrpLit + "\" not found).", "OK");
                return;
            }
            int n = 0;
            foreach (var m in Materials())
            {
                if (m.shader.name != "Standard") continue;
                var c = Snapshot.From(m);
                m.shader = lit;
                c.ApplyUrp(m);
                EditorUtility.SetDirty(m);
                n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Conveyor Sushi Shop] converted {n} materials to URP Lit");
        }

        [MenuItem("Tools/Conveyor Sushi Shop/Convert Materials to Built-in")]
        public static void ToBuiltIn()
        {
            var std = Shader.Find("Standard");
            int n = 0;
            foreach (var m in Materials())
            {
                if (m.shader.name != UrpLit) continue;
                var c = Snapshot.FromUrp(m);
                m.shader = std;
                c.ApplyStandard(m);
                EditorUtility.SetDirty(m);
                n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Conveyor Sushi Shop] converted {n} materials to Built-in Standard");
        }

        static Material[] Materials() =>
            AssetDatabase.FindAssets("t:Material", MaterialFolders.Where(AssetDatabase.IsValidFolder).ToArray())
                .Select(g => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(m => m).ToArray();

        // Shader-independent copy of everything the pack uses
        struct Snapshot
        {
            public Texture albedo, normal, metalGloss, emissionMap;
            public Vector2 scale, offset;
            public Color color, emission;
            public float metallic, smoothness, glossMapScale;
            public bool transparent, emissive;

            public static Snapshot From(Material m) => new Snapshot
            {
                albedo = m.GetTexture("_MainTex"),
                scale = m.GetTextureScale("_MainTex"),
                offset = m.GetTextureOffset("_MainTex"),
                color = m.GetColor("_Color"),
                normal = m.IsKeywordEnabled("_NORMALMAP") ? m.GetTexture("_BumpMap") : null,
                metalGloss = m.IsKeywordEnabled("_METALLICGLOSSMAP") ? m.GetTexture("_MetallicGlossMap") : null,
                metallic = m.GetFloat("_Metallic"),
                smoothness = m.GetFloat("_Glossiness"),
                glossMapScale = m.GetFloat("_GlossMapScale"),
                emissive = m.IsKeywordEnabled("_EMISSION"),
                emission = m.GetColor("_EmissionColor"),
                emissionMap = m.GetTexture("_EmissionMap"),
                transparent = m.renderQueue >= 3000,
            };

            public static Snapshot FromUrp(Material m) => new Snapshot
            {
                albedo = m.GetTexture("_BaseMap"),
                scale = m.GetTextureScale("_BaseMap"),
                offset = m.GetTextureOffset("_BaseMap"),
                color = m.GetColor("_BaseColor"),
                normal = m.GetTexture("_BumpMap"),
                metalGloss = m.GetTexture("_MetallicGlossMap"),
                metallic = m.GetFloat("_Metallic"),
                smoothness = m.GetFloat("_Smoothness"),
                glossMapScale = m.GetFloat("_Smoothness"),
                emissive = m.IsKeywordEnabled("_EMISSION"),
                emission = m.GetColor("_EmissionColor"),
                emissionMap = m.GetTexture("_EmissionMap"),
                transparent = m.GetFloat("_Surface") > 0.5f,
            };

            public void ApplyUrp(Material m)
            {
                m.SetTexture("_BaseMap", albedo);
                m.SetTextureScale("_BaseMap", scale);
                m.SetTextureOffset("_BaseMap", offset);
                m.SetColor("_BaseColor", color);
                m.SetTexture("_BumpMap", normal);
                Keyword(m, "_NORMALMAP", normal);
                m.SetTexture("_MetallicGlossMap", metalGloss);
                Keyword(m, "_METALLICSPECGLOSSMAP", metalGloss);
                m.SetFloat("_Metallic", metallic);
                m.SetFloat("_Smoothness", metalGloss ? glossMapScale : smoothness);
                m.SetFloat("_SmoothnessTextureChannel", 0);
                Emission(m);
                if (transparent)
                {
                    m.SetFloat("_Surface", 1);
                    m.SetFloat("_Blend", 0);   // Alpha + preserve specular (URP sets _ALPHAPREMULTIPLY_ON): clear glass that keeps its highlights
                    m.SetFloat("_BlendModePreserveSpecular", 1);
                    m.SetOverrideTag("RenderType", "Transparent");
                    m.SetInt("_SrcBlend", (int)BlendMode.One);
                    m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                    m.SetInt("_ZWrite", 0);
                    m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                    m.SetShaderPassEnabled("DepthOnly", false);
                    m.SetShaderPassEnabled("ShadowCaster", false);
                    m.renderQueue = (int)RenderQueue.Transparent;
                }
                else
                {
                    m.SetFloat("_Surface", 0);
                    m.renderQueue = -1;
                }
            }

            public void ApplyStandard(Material m)
            {
                m.SetTexture("_MainTex", albedo);
                m.SetTextureScale("_MainTex", scale);
                m.SetTextureOffset("_MainTex", offset);
                m.SetColor("_Color", color);
                m.SetTexture("_BumpMap", normal);
                Keyword(m, "_NORMALMAP", normal);
                m.SetTexture("_MetallicGlossMap", metalGloss);
                Keyword(m, "_METALLICGLOSSMAP", metalGloss);
                m.SetFloat("_Metallic", metallic);
                m.SetFloat("_Glossiness", smoothness);
                m.SetFloat("_GlossMapScale", glossMapScale);
                Emission(m);
                if (transparent)
                {
                    m.SetFloat("_Mode", 3);
                    m.SetOverrideTag("RenderType", "Transparent");
                    m.SetInt("_SrcBlend", (int)BlendMode.One);
                    m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                    m.SetInt("_ZWrite", 0);
                    m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                    m.renderQueue = (int)RenderQueue.Transparent;
                }
            }

            void Emission(Material m)
            {
                if (!emissive) { m.DisableKeyword("_EMISSION"); return; }
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission);
                m.SetTexture("_EmissionMap", emissionMap);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }

            static void Keyword(Material m, string k, Object on)
            {
                if (on) m.EnableKeyword(k); else m.DisableKeyword(k);
            }
        }
    }
}
