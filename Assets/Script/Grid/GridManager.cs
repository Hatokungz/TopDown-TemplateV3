using System;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : BaseBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private Grid grid;
    [SerializeField] private int width;
    [SerializeField] private int height;
    private GridCell[,] cells;

    public static GridManager Instance { get; private set; }
    public int Width => width;
    public int Height => height;

    protected override void Awake()
    {
        if (!InitializeSelf())
            return;

        base.Awake();
        InitializeGrid();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
    private bool InitializeSelf()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return false;
        }
        Instance = this;
        return true;
    }

    private Vector2Int GridToIndex(int x, int y)
    {
        return new Vector2Int(
            x + width / 2,
            y + height / 2
        );
    }

    public bool IsInsideGrid(int x, int y)
    {
        Vector2Int index = GridToIndex(x, y);

        return index.x >= 0 && index.x < width
            && index.y >= 0 && index.y < height;
    }

    public bool IsInsideGrid(Vector3Int position)
    {
        return IsInsideGrid(position.x, position.y);
    }

    public bool TryGetGrid(int x, int y, out GridCell cell)
    {
        cell = null;

        if (!IsInsideGrid(x, y))
            return false;

        Vector2Int index = GridToIndex(x, y);

        cell = cells[index.x, index.y];
        return true;
    }

    public bool TryGetGrid(Vector3Int position, out GridCell cell)
    {
        return TryGetGrid(position.x, position.y, out cell);
    }

    public List<GridCell> GetNeighborList(GridCell currentCell)
    {
        List<GridCell> neighborList = new(8);
        int x = currentCell.Coordinates.x;
        int y = currentCell.Coordinates.y;

        if (TryGetGrid(x + 1, y, out GridCell right))
            neighborList.Add(right);

        if (TryGetGrid(x - 1, y, out GridCell left))
            neighborList.Add(left);

        if (TryGetGrid(x, y + 1, out GridCell up))
            neighborList.Add(up);

        if (TryGetGrid(x, y - 1, out GridCell down))
            neighborList.Add(down);

        if (TryGetGrid(x + 1, y + 1, out GridCell rightUp)
            && right != null && up != null
            && right.IsWalkable && up.IsWalkable)
            neighborList.Add(rightUp);

        if (TryGetGrid(x - 1, y - 1, out GridCell leftDown)
            && left != null && down != null
            && left.IsWalkable && down.IsWalkable)
            neighborList.Add(leftDown);

        if (TryGetGrid(x - 1, y + 1, out GridCell leftUp)
            && left != null && up != null
            && left.IsWalkable && up.IsWalkable)
            neighborList.Add(leftUp);

        if (TryGetGrid(x + 1, y - 1, out GridCell rightDown)
            && right != null && down != null
            && right.IsWalkable && down.IsWalkable)
            neighborList.Add(rightDown);

        return neighborList;

    }

    public Vector3Int WorldToCell(Vector3 worldPosition)
    {
        return grid != null ?
               grid.WorldToCell(worldPosition)
            : throw new NullReferenceException();
    }

    public Vector3 GetCellCenter(Vector3Int gridPosition)
    {
        return grid != null ?
               grid.GetCellCenterWorld(gridPosition)
            : throw new NullReferenceException();
    }

    public Vector3 GetWorldPosition(GridCell cell)
    {
        return grid.GetCellCenterWorld(
            new Vector3Int(
                cell.Coordinates.x,
                cell.Coordinates.y,
                0
            )
        );
    }


    private void InitializeGrid()
    {
        if (grid == null)
            grid = FindAnyObjectByType<Grid>();

        if (width <= 0 || height <= 0)
            return;

        cells = new GridCell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cells[x, y] = new GridCell(
                    x - width / 2,
                    y - height / 2
                );
            }
        }

        Debug.Log($"Grid position: {grid.transform.position}");

        TryGetGrid(-2, -2, out GridCell startCell);
        TryGetGrid(0, 0, out GridCell originCell);
        TryGetGrid(2, 2, out GridCell endCell);

        Debug.Log($"Start world: {GetWorldPosition(startCell)}");
        Debug.Log($"Origin world: {GetWorldPosition(originCell)}");
        Debug.Log($"End world: {GetWorldPosition(endCell)}");

    }

}