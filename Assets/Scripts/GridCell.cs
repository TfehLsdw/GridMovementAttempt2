using UnityEditor.Rendering;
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

    private static readonly float _defaultG = 9999999f;
    private static readonly float _defaultH = 0f;

    public float CostG = _defaultG; //G needs to start super high for A* pathfinding to work properly
    public float CostH = _defaultH;
    public float CostF => CostG + CostH;

    public GridCell Parent;
    public bool Discovered = false;

    public void ResetPathfindingData()
    {
        CostG = _defaultG;
        CostH = _defaultH;
        Parent = null;
        Discovered = false;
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

    //public transform getcelltop?
}
