using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Test : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PathFinding pathFinding;
    [SerializeField] private GridManager gridManager;

    [Header("Path Test")]
    [SerializeField] private Vector2Int startPosition = new(-4, -4);
    [SerializeField] private Vector2Int endPosition = new(4, 4);
    [SerializeField] private bool runOnStart = true;
    [SerializeField] private bool drawPath = true;

    private List<GridCell> currentPath;

    private void Awake()
    {
        if (pathFinding == null)
            pathFinding = FindAnyObjectByType<PathFinding>();

        if (gridManager == null)
            gridManager = GridManager.Instance != null
                ? GridManager.Instance
                : FindAnyObjectByType<GridManager>();
    }

    private IEnumerator Start()
    {
        if (!runOnStart)
            yield break;

        // Let other components finish their Start initialization first.
        yield return null;
        RunPathTest();
    }

    [ContextMenu("Run Path Test")]
    public void RunPathTest()
    {
        if (pathFinding == null || gridManager == null)
        {
            Debug.LogError("Test: PathFinding or GridManager reference is missing.", this);
            currentPath = null;
            return;
        }

        currentPath = pathFinding.FindPath(startPosition, endPosition);

        if (currentPath == null)
        {
            Debug.LogWarning(
                $"Test: No path found from {startPosition} to {endPosition}.",
                this
            );
            return;
        }

        StringBuilder message = new();
        message.AppendLine($"Path found: {currentPath.Count} cells");

        foreach (GridCell cell in currentPath)
            message.AppendLine(cell.Coordinates.ToString());

        Debug.Log(message.ToString(), this);
    }

    private void OnDrawGizmos()
    {
        if (!drawPath || currentPath == null || gridManager == null)
            return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < currentPath.Count; i++)
        {
            Vector3 current = gridManager.GetWorldPosition(currentPath[i]);
            Gizmos.DrawSphere(current, 0.12f);

            if (i == 0)
                continue;

            Vector3 previous = gridManager.GetWorldPosition(currentPath[i - 1]);
            Gizmos.DrawLine(previous, current);
        }

        if (currentPath.Count == 0)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(gridManager.GetWorldPosition(currentPath[0]), 0.18f);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(
            gridManager.GetWorldPosition(currentPath[currentPath.Count - 1]),
            0.18f
        );
    }
}
