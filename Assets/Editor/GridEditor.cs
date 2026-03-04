using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(Grid))]
public class GridEditor : Editor
{
    private Grid grid;

    private void OnSceneGUI()
    {
        grid = (Grid)target;

        
        Vector3 gridStart = grid.transform.position;
        Vector3 gridEnd = gridStart + new Vector3(grid.width * grid.offset, 0, grid.height * grid.offset);

        
        Handles.color = Color.green;
        var fmh_20_13_638693592046160903 = Quaternion.identity; Vector3 newEnd = Handles.FreeMoveHandle(
            gridEnd,
            0.5f,
            Vector3.one * 0.5f,
            Handles.SphereHandleCap
        );

      
        if (newEnd != gridEnd)
        {
            Undo.RecordObject(grid, "Resize Grid");
            Vector3 delta = newEnd - gridStart;

            grid.width = Mathf.Max(1, Mathf.RoundToInt(delta.x / grid.offset));
            grid.height = Mathf.Max(1, Mathf.RoundToInt(delta.z / grid.offset));

            
            SceneView.RepaintAll();
        }
        
        Handles.DrawWireCube(
            gridStart + new Vector3(grid.width * grid.offset / 2, 0, grid.height * grid.offset / 2),
            new Vector3(grid.width * grid.offset, 0, grid.height * grid.offset)
        );
    }
}
