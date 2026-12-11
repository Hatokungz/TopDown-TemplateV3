
using UnityEngine;

[System.Serializable]
public class GridCell
{
    public Vector2Int Coordinates { get; }

    public int gCost;
    public int hCost;
    public int fCost;
    public GridCell CameFromCell { get; set; }
    public bool IsWalkable { get; set; } = true;

    public GridCell(int x, int y)
    {
        Coordinates = new Vector2Int(x, y);
    }

    public void CalculateFCost()
    {
        fCost = gCost + hCost;
    }
}