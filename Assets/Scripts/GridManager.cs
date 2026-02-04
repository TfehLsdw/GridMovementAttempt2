using System;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    [SerializeField] private int _gridWidth = 5;
    [SerializeField] private int _gridHeight = 5;
    [SerializeField] private float _cellSpacing = 0.1f; //make it affect camera
    [SerializeField] private float _cellSize = 1f; //make it affect cell size
    //[SerializeField] private float _heightOffset = 0f;
    [SerializeField] private GridCell _cellPrefab;

    private Vector3 _gridOrigin = Vector3.zero;
    private Grid2D<GridCell> _grid;

    public Grid2D<GridCell> Grid => _grid;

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


        Debug.Log(Vector3.Distance(_grid.GetGridObject(0, 0).transform.position, _grid.GetGridObject(12, 3).transform.position));
        Debug.Log(Vector3.Distance(_grid.GetGridObject(0, 6).transform.position, _grid.GetGridObject(12, 3).transform.position));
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
    }

    private void Click()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray mouseRay = Camera.main.ScreenPointToRay(mousePos);

        if (!Physics.Raycast(mouseRay, out RaycastHit rayHit)) return;

        GameObject hitObject = rayHit.collider.gameObject;

        //temporary thing to change the colors according to a path from 0 0
        int xPos = hitObject.GetComponent<GridCell>().X;
        int zPos = hitObject.GetComponent<GridCell>().Z;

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

        Point zerozero = new(0,6);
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
    
