using UnityEngine;
using UnityEditor;

public class PlacementTool : EditorWindow
{
    GameObject objectA;
    GameObject objectB;

    float gap = 0f;

    enum Direction { Right, Left, Above, Below }
    Direction direction = Direction.Right;

    [MenuItem("Tools/Placement Tool")]
    public static void ShowWindow()
    {
        GetWindow<PlacementTool>("Placement Tool");
    }

    void OnGUI()
    {
        GUILayout.Label("Object Placement with Gap", EditorStyles.boldLabel);

        objectA = (GameObject)EditorGUILayout.ObjectField("Object A", objectA, typeof(GameObject), true);
        objectB = (GameObject)EditorGUILayout.ObjectField("Object B", objectB, typeof(GameObject), true);

        gap = EditorGUILayout.FloatField("Gap (meters)", gap);

        direction = (Direction)EditorGUILayout.EnumPopup("Direction", direction);

        if (GUILayout.Button("Place Object B"))
        {
            if (objectA && objectB)
                PlaceB();
            else
                Debug.LogWarning("Please assign both Object A and Object B.");
        }
    }

    void PlaceB()
    {
        Vector3 posA = objectA.transform.position;

        // Read sizes (ProBuilder objects use mesh.bounds)
        Bounds boundsA = GetBounds(objectA);
        Bounds boundsB = GetBounds(objectB);

        float sizeA_X = boundsA.size.x;
        float sizeA_Z = boundsA.size.z;

        float sizeB_X = boundsB.size.x;
        float sizeB_Z = boundsB.size.z;

        Vector3 newPos = objectB.transform.position;

        switch (direction)
        {
            case Direction.Right:
                newPos.x = posA.x + (sizeA_X / 2f) + gap + (sizeB_X / 2f);
                break;

            case Direction.Left:
                newPos.x = posA.x - (sizeA_X / 2f) - gap - (sizeB_X / 2f);
                break;

            case Direction.Above:
                newPos.z = posA.z + (sizeA_Z / 2f) + gap + (sizeB_Z / 2f);
                break;

            case Direction.Below:
                newPos.z = posA.z - (sizeA_Z / 2f) - gap - (sizeB_Z / 2f);
                break;
        }

        Undo.RecordObject(objectB.transform, "Move Object B");
        objectB.transform.position = newPos;

        Debug.Log("Placed B at: " + newPos);
    }

    Bounds GetBounds(GameObject obj)
    {
        Renderer r = obj.GetComponent<Renderer>();
        if (r) return r.bounds;

        // fallback for ProBuilder MeshFilters
        MeshFilter mf = obj.GetComponent<MeshFilter>();
        if (mf && mf.sharedMesh) return mf.sharedMesh.bounds;

        return new Bounds(Vector3.zero, Vector3.one);
    }
}
