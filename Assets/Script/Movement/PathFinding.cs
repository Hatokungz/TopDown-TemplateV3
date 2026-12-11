using System.Collections.Generic;
using UnityEngine;

public class PathFinding : BaseBehaviour
{

    private const int MOVE_STRAIGHT_COST = 10;
    private const int MOVE_DIAGONAL_COST = 14;

    [Header("Settings")]
    [SerializeField] private GridManager gridManager;

    private List<GridCell> openList = new(100);
    private List<GridCell> closeList = new(100);

    private void Start()
    {
        gridManager = GridManager.Instance;
    }


    public List<GridCell> FindPath(int startX, int startY, int endX, int endY)
    {
        if (!gridManager.TryGetGrid(startX, startY, out GridCell startCell))
            return null;

        if (!gridManager.TryGetGrid(endX, endY, out GridCell endCell))
            return null;

        if (!startCell.IsWalkable || !endCell.IsWalkable)
            return null;



        openList.Clear();
        closeList.Clear();

        openList.Add(startCell);

        for (int x = 0; x < gridManager.Width; x++)
        {
            for (int y = 0; y < gridManager.Height; y++)
            {
                int gridX = x - gridManager.Width / 2;
                int gridY = y - gridManager.Height / 2;

                if (!gridManager.TryGetGrid(gridX, gridY, out GridCell cell))
                    continue;

                cell.gCost = int.MaxValue;
                cell.hCost = 0;
                cell.CalculateFCost();
                cell.CameFromCell = null;
            }
        }

        startCell.gCost = 0;
        startCell.hCost = CalculateDistanceCost(startCell, endCell);
        startCell.CalculateFCost();

        while (openList.Count > 0)
        {
            GridCell currentCell = GetLowestFCostCell(openList);
            if (currentCell == endCell)
            {
                return CalculatePath(endCell);
            }

            openList.Remove(currentCell);
            closeList.Add(currentCell);

            foreach (GridCell cell in gridManager.GetNeighborList(currentCell))
            {
                if (!cell.IsWalkable) continue;
                if (closeList.Contains(cell)) continue;

                int tentativeGCost = currentCell.gCost + CalculateDistanceCost(currentCell, cell);
                if (tentativeGCost < cell.gCost)
                {
                    cell.CameFromCell = currentCell;
                    cell.gCost = tentativeGCost;
                    cell.hCost = CalculateDistanceCost(cell, endCell);
                    cell.CalculateFCost();

                    if (!openList.Contains(cell))
                        openList.Add(cell);
                }
            }
        }

        return null;

    }
    public List<GridCell> FindPath(Vector3Int startPosition, Vector3Int endPosition)
    {
        return FindPath(startPosition.x, startPosition.y, endPosition.x, endPosition.y);
    }

    public List<GridCell> FindPath(Vector2Int startPosition, Vector2Int endPosition)
    {
        return FindPath(startPosition.x, startPosition.y, endPosition.x, endPosition.y);
    }

    private List<GridCell> CalculatePath(GridCell endCell)
    {
        List<GridCell> path = new();
        path.Add(endCell);
        GridCell currentCell = endCell;
        while (currentCell.CameFromCell != null)
        {
            path.Add(currentCell.CameFromCell);
            currentCell = currentCell.CameFromCell;
        }
        path.Reverse();
        return path;
    }

    private int CalculateDistanceCost(GridCell a, GridCell b)
    {
        int xDistance = Mathf.Abs(a.Coordinates.x - b.Coordinates.x);
        int yDistance = Mathf.Abs(a.Coordinates.y - b.Coordinates.y);
        int remaining = Mathf.Abs(xDistance - yDistance);
        return MOVE_DIAGONAL_COST * Mathf.Min(xDistance, yDistance) + MOVE_STRAIGHT_COST * remaining;
    }

    private GridCell GetLowestFCostCell(List<GridCell> cellList)
    {
        GridCell lowestFCostCell = cellList[0];

        for (int i = 1; i < cellList.Count; i++)
        {
            if (cellList[i].fCost < lowestFCostCell.fCost)
            {
                lowestFCostCell = cellList[i];
            }
        }
        return lowestFCostCell;
    }


}
