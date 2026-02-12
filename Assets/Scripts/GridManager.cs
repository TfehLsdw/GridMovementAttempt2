using System;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.UI.CanvasScaler;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    [SerializeField] private int _gridWidth = 5;
    [SerializeField] private int _gridHeight = 5;
    [SerializeField] private float _cellSpacing = 0.1f; //make it affect camera
    [SerializeField] private float _cellSize = 1f; //make it affect cell size
    //[SerializeField] private float _heightOffset = 0f; // <--- will be used for unit positioning
    [SerializeField] private GridCell _cellPrefab;

    private Vector3 _gridOrigin = Vector3.zero;
    private Grid2D<GridCell> _grid;

    public Grid2D<GridCell> Grid => _grid;

    //temporary unit things
    [SerializeField] private GridUnit _unitPrefab;
    private GridUnit _unit;
    private Point _unitPos;

    private Pathfinder _pathfinder;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        //grid
        _grid = new(_gridWidth, _gridHeight, _gridOrigin, _cellSize, _cellSpacing);
        InstantiateGrid();

        //temporary unit things

        _unitPos = new(0,0);

        Vector3 unitWorldPos = new(0f,0.55f,0f);
        _unit = Instantiate(_unitPrefab, unitWorldPos, Quaternion.identity);

        // the movement: gets the next tile and moves to it
        //inputs needed for the movement
        /*
        - next tile to move to
         */
    }

    private void InstantiateGrid()
    {
        if (_cellPrefab == null)
        {
            Debug.LogError("No cellPrefab found, has it been assigned? exiting grid creation");
            return;
        }

        for (var x = 0; x < _gridWidth; x++)
        {
            for (var z = 0; z < _gridHeight; z++)
            {
                Vector3 worldPosition = _grid.GetWorldPosition(x, z);
                GridCell cell = Instantiate(_cellPrefab, worldPosition, Quaternion.identity, this.transform);

                bool randomWalkableTemp = true;
                if (UnityEngine.Random.Range(0, 20) >= 18)
                {
                    randomWalkableTemp = false;
                    cell.GetComponent<GridCellVisual>().ChangeColorToOrange();
                }

                cell.Init(x, z, randomWalkableTemp);
                _grid.SetGridObject(x, z, cell);
            }
        }
    }

    //SPLIT LATER
    private void Update()
    {
        //clicking
        //SPLIT LATER
        var currMouse = Mouse.current;
        if (currMouse == null) return;

        if (currMouse.leftButton.wasPressedThisFrame)
        {
            Click();
        }

        //temp unit things
        //SPLIT LATER
        Vector3 newUnitWorldPos = new(0f, 0.55f, 5f);
        Vector3 oldUnitWorldPos = new(0f, 0.55f, 0f);
        if (_unit.transform.position != newUnitWorldPos)
        {
            _unit.transform.position = Vector3.MoveTowards(_unit.transform.position, newUnitWorldPos, 0.1f);
        }
    }

    private void Click()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray mouseRay = Camera.main.ScreenPointToRay(mousePos);

        if (!Physics.Raycast(mouseRay, out RaycastHit rayHit)) return;

        GameObject hitObject = rayHit.collider.gameObject;

       
        TempChangePathToRedMethod(hitObject);
    }

    private void TempChangePathToRedMethod(GameObject cellObject)
    {
        //temporary thing to change the colors according to a path from 0 0
        int xPos = cellObject.GetComponent<GridCell>().X;
        int zPos = cellObject.GetComponent<GridCell>().Z;

        for (var x = 0; x < _gridWidth; x++)
        {
            for (var z = 0; z < _gridHeight; z++)
            {
                GridCell cell = Grid.GetGridObject(x, z);
                if (!cell.IsWalkable) continue;
                cell.GetComponent<GridCellVisual>().ChangeColorToWhite();
            }
        }
        _pathfinder = new(false, _grid);

        Point zerozero = new(0, 0);
        Point targetPoint = new(xPos, zPos);

        List<GridCell> path = _pathfinder.Search(zerozero, targetPoint);

        if (path != null)
        {
            foreach (GridCell cell in path)
            {
                cell.GetComponent<GridCellVisual>().ChangeColorToRed();
            }
        }
    }

    //this would have been really nice to have inside the Grid2D class but oh well
    //I mean there basically is something like this with "is valid grid position" but thats for the validation
    //so I could and probably should move this to the pathfinder class
    public List<GridCell> GetCellNeighbors(GridCell cell, bool includeDiagonals = false)
    {
        List<(int dirX, int dirZ)> directions = new()
        {
            (-1, 0),
            (1, 0),
            (0, -1),
            (0, 1)
        };

        if (includeDiagonals)
        {
            directions.Add((-1, -1));
            directions.Add((-1, 1));
            directions.Add((1, 1));
            directions.Add((1, -1));
        }

        List<GridCell> Neighbors = new();

        foreach ((int dirX, int dirZ) in directions)
        {
            int neighborX = cell.X + dirX;
            int neighborZ = cell.Z + dirZ;

            if ((neighborX < 0 || neighborX > _gridWidth - 1) ||
                (neighborZ < 0 || neighborZ > _gridHeight - 1)) continue;

            GridCell neighborCell = _grid.GetGridObject(neighborX, neighborZ);
            //Debug.Log(neighborCell.name);
            Neighbors.Add(neighborCell);
        }

        return Neighbors;
    }
}
    
