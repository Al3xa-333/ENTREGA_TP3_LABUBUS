// =====================================================
// LivingRoomTextureAssigner.cs
// Copiá este archivo en Assets/Editor/ de tu proyecto Unity
// Luego andá a Tools > Assign Living Room Textures
// =====================================================

using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class LivingRoomTextureAssigner : EditorWindow
{
    private static Dictionary<string, string> textureMap = new Dictionary<string, string>
    {
        { "Almohadas",   "Almohadas_Diffuse" },
        { "Bowl_Frutas", "Bowl_Frutas_Diffuse" },
        { "Control",     "Control_Diffuse" },
        { "Cortinas",    "Cortinas_Diffuse" },
        { "Cuadro",      "Cuadro_Diffuse" },
        { "Estante",     "Estante_Diffuse" },
        { "Lampara",     "Lampara_Diffuse" },
        { "Mate_Termo",  "Mate_Termo_Diffuse" },
        { "Mesa",        "Mesa_Diffuse" },
        { "Mesita",      "Mesita_Diffuse" },
        { "Pared",       "Pared_Diffuse" },
        { "Puerta",      "Puerta_Diffuse" },
        { "Sillas",      "Sillas_Diffuse" },
        { "Sofa",        "Sofa_Diffuse" },
        { "TV_Rack",     "TV_Rack_Diffuse" },
        { "Ventana",     "Ventana_Diffuse" },
    };

    private string modelsPath    = "Assets/LivingRoom_Unity/Models";
    private string texturesPath  = "Assets/LivingRoom_Unity/Textures";
    private string materialsPath = "Assets/LivingRoom_Unity/Materials";
    private Vector2 scroll;
    private System.Collections.Generic.List<string> log = new System.Collections.Generic.List<string>();

    [MenuItem("Tools/Assign Living Room Textures")]
    public static void ShowWindow()
    {
        GetWindow<LivingRoomTextureAssigner>("Living Room Textures");
    }

    void OnGUI()
    {
        GUILayout.Label("Living Room Texture Assigner", EditorStyles.boldLabel);
        GUILayout.Space(8);
        modelsPath    = EditorGUILayout.TextField("Models Path",    modelsPath);
        texturesPath  = EditorGUILayout.TextField("Textures Path",  texturesPath);
        materialsPath = EditorGUILayout.TextField("Materials Path", materialsPath);
        GUILayout.Space(10);
        if (GUILayout.Button("Assign All Textures", GUILayout.Height(40)))
        {
            log.Clear();
            AssignAllTextures();
        }
        GUILayout.Space(8);
        GUILayout.Label("Log:", EditorStyles.boldLabel);
        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(300));
        foreach (var line in log)
        {
            Color prev = GUI.color;
            GUI.color = line.StartsWith("✓") ? Color.green :
                        line.StartsWith("✗") ? Color.red   : Color.white;
            GUILayout.Label(line);
            GUI.color = prev;
        }
        EditorGUILayout.EndScrollView();
    }

    void AssignAllTextures()
    {
        if (!AssetDatabase.IsValidFolder(materialsPath))
        {
            AssetDatabase.CreateFolder(
                System.IO.Path.GetDirectoryName(materialsPath),
                System.IO.Path.GetFileName(materialsPath));
        }

        int success = 0, failed = 0;

        foreach (var pair in textureMap)
        {
            string assetName   = pair.Key;
            string textureName = pair.Value;

            string[] texGuids = AssetDatabase.FindAssets(textureName + " t:Texture2D", new[] { texturesPath });
            if (texGuids.Length == 0)
            {
                log.Add($"✗ Textura no encontrada: {textureName}");
                failed++; continue;
            }
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(texGuids[0]));

            string[] modelGuids = AssetDatabase.FindAssets(assetName + " t:GameObject", new[] { modelsPath });
            if (modelGuids.Length == 0)
            {
                log.Add($"✗ Modelo no encontrado: {assetName}");
                failed++; continue;
            }
            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(modelGuids[0]));

            string matPath = $"{materialsPath}/{assetName}_Mat.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.SetTexture("_BaseMap", tex);
            mat.SetTexture("_MainTex", tex);
            mat.SetFloat("_Smoothness", 0.0f);
            EditorUtility.SetDirty(mat);

            var renderers = modelAsset.GetComponentsInChildren<Renderer>(true);
            foreach (var rend in renderers)
            {
                var mats = new Material[rend.sharedMaterials.Length];
                for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                rend.sharedMaterials = mats;
            }
            log.Add($"✓ {assetName} → {textureName}.png ({renderers.Length} renderers)");
            success++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.Add("─────────────────────────────────");
        log.Add($"Resultado: {success} OK  |  {failed} errores");
    }
}
