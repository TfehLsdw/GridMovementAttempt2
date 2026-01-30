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


    public GridCell Parent;

    public int CostG = 9999999; //G needs to start super high for A* pathfinding to work properly
    public int CostH = 0;
    public int CostF => CostG + CostH;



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
