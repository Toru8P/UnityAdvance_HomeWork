#if UNITY_EDITOR
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public static class BakeAllNavMeshes
{
    [MenuItem("Tools/NavMesh/Bake ALL NavMeshSurfaces (Scene)")]
    public static void BakeAll()
    {
        // Finds all NavMeshSurface components currently loaded in the active scene(s)
        var surfaces = Object.FindObjectsByType<NavMeshSurface>(FindObjectsSortMode.None);

        if (surfaces == null || surfaces.Length == 0)
        {
            Debug.Log("No NavMeshSurface components found.");
            return;
        }

        int baked = 0;
        foreach (var s in surfaces)
        {
            if (s == null || !s.isActiveAndEnabled) continue;

            s.BuildNavMesh();
            baked++;
            Debug.Log($"Baked NavMeshSurface: {s.gameObject.name}");
        }

        Debug.Log($"Done. Baked {baked}/{surfaces.Length} NavMeshSurface(s).");
    }
}
#endif
