using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Darken Sewer Shaft. The hole from the station down into the sewers (x 118-122)
    /// showed bare paper between the station's floor line and the sewers' backdrop: the station's
    /// drawings end just under its floor and the sewers' start at their rock ceiling. It's painted in
    /// the rock's dark ink there (`Level/Shaft/Hole`), so it reads as a hole through the ground. Only
    /// added if it isn't there yet.
    /// </summary>
    public static class ShaftHoleSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";

        // The hole: from the station platform's end to the rock on the right, from the station's floor
        // line down to the sewers' backdrop (a hair into it, so no seam shows).
        const float Left = 118f, Right = 122f, Top = -8f, Bottom = -10.05f;

        [MenuItem("Tools/NoRegRats/Darken Sewer Shaft")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform shaft = GameObject.Find("Level").transform.Find("Shaft");
            if (shaft.Find("Hole") != null)
            {
                Debug.Log("ShaftHoleSetup: the hole is already painted.");
                return;
            }
            var block = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Block.prefab").GetComponent<SpriteRenderer>();
            var hole = new GameObject("Hole").transform;
            hole.SetParent(shaft, false);
            // Drawn like the rock blocks (their colour and order: in front of the backdrops, behind the
            // platform drawing, props and characters).
            Box(hole, "Rock", Left, Right, Bottom, Top, block, block.color, 0);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("ShaftHoleSetup: done.");
        }

        // A plain coloured rectangle without a collider.
        static void Box(Transform parent, string name, float left, float right, float bottom, float top, SpriteRenderer look, Color color, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.sprite = look.sprite;
            r.sharedMaterial = look.sharedMaterial;
            r.sortingLayerID = look.sortingLayerID;
            r.color = color;
            r.sortingOrder = order;
            r.transform.SetParent(parent, false);
            r.transform.position = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, 0f);
            r.transform.localScale = new Vector3(right - left, top - bottom, 1f);
        }
    }
}
