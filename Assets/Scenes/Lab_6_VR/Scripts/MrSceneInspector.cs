using UnityEngine;
using Meta.XR.MRUtilityKit;

public class MRSceneInspector : MonoBehaviour
{
    private void Start()
    {
        if (MRUK.Instance == null)
        {
            Debug.LogError("MRUK instance not found!");
            return;
        }

        MRUK.Instance.RegisterSceneLoadedCallback(
            OnSceneLoaded
        );
    }

    private void OnSceneLoaded()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        if (room == null)
        {
            Debug.LogError("No room data loaded.");
            return;
        }

        int floorCount = 0;
        int wallCount = 0;
        int tableCount = 0;

        Debug.Log("=== MR SCENE DATA ===");

        foreach (MRUKAnchor anchor in room.Anchors)
        {
            Debug.Log(
                "Detected: " + anchor.Label +
                " | Position: " + anchor.transform.position
            );

            if (anchor.HasAnyLabel(
                MRUKAnchor.SceneLabels.FLOOR))
            {
                floorCount++;
            }

            if (anchor.HasAnyLabel(
                MRUKAnchor.SceneLabels.WALL_FACE))
            {
                wallCount++;
            }

            if (anchor.HasAnyLabel(
                MRUKAnchor.SceneLabels.TABLE))
            {
                tableCount++;
            }
        }

        Debug.Log("Floors: " + floorCount);
        Debug.Log("Walls: " + wallCount);
        Debug.Log("Tables: " + tableCount);

        Debug.Log("=== SCENE LOADING COMPLETED ===");
    }
}