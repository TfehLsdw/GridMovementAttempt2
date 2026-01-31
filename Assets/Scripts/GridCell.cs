using UnityEngine;

public class GridCell : MonoBehaviour
{
    private int _x, _z;
    private bool _isWalkable;
    private int _movementCost;
    public int X => _x;
    public int Z => _z;
    public bool IsWalkable => _isWalkable;
    public int MovementCost => _movementCost;

    private static int _defaultG = 9999999;
    private static int _defaultH = 0;

    public GridCell Parent;

    public int CostG = _defaultG; //G needs to start super high for A* pathfinding to work properly
    public int CostH = _defaultH;
    public int CostF => CostG + CostH;


    public void ResetAstarData()
    {
        CostG = _defaultG;
        CostH = _defaultH;
        Parent = null;
    }

    public void Init(int xIndex, int zIndex, bool isWalkable = true, int movementCost = 1)
    {
        _x = xIndex;
        _z = zIndex;

        _isWalkable = isWalkable;
        _movementCost = movementCost;

        string cellName = ($"cell{_x}_{_z}");
        gameObject.name = cellName;
    }
}
