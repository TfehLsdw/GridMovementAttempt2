using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.CanvasScaler;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    //add events here because everyone in the game already know about this
    public event Action CellClicked;
    public event Action UnitClicked;

    [Header("Grid Settings")]
    [SerializeField] private int _gridWidth = 5;
    [SerializeField] private int _gridHeight = 5;
    [SerializeField] private float _cellSpacing = 0.1f; //make it affect camera
    [SerializeField] private float _cellSize = 1f; //make it affect cell size
    //[SerializeField] private float _heightOffset = 0f; // <--- will be used for unit positioning
    [SerializeField] private GridCell _cellPrefab;
    [SerializeField] private Transform _gridRoot;

    private Vector3 _gridOrigin = Vector3.zero;
    private Grid2D<GridCell> _grid;

    public Grid2D<GridCell> Grid => _grid;

    private GridUnit _selectedUnit;

    //unit things
    [SerializeField] private GridUnit _unitPrefab;
    private GridUnit _unit;

    //[SerializeField] private UnitController _unitController;
   // private UnitController _unitController2;

    private Pathfinder _pathfinder;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);

        //grid
        _grid = new(_gridWidth, _gridHeight, _gridOrigin, _cellSize, _cellSpacing);
        InstantiateGrid();

        //unit things
        //_unitController2 = Instantiate(_unitController, Vector3.zero, Quaternion.identity);

        /*
        Vector3 unitWorldPos = _grid.GetWorldPosition(4, 2, 0.55f);
        _unit = Instantiate(_unitPrefab, unitWorldPos, Quaternion.identity);

        _unit.Init(4, 2, false, 7, 7);*/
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
                GridCell cell = Instantiate(_cellPrefab, worldPosition, Quaternion.identity, _gridRoot);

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
        var currMouse = Mouse.current;
        if (currMouse == null) return;
        
        if (currMouse.leftButton.wasPressedThisFrame)
        {
            Click();
        }

        //highlighting thing
        var unitController = FindFirstObjectByType<UnitController>(); //temporary for testing
        if (unitController.SelectedUnit != null)
        {
            //this is a temporary method to highlight reachable cells
            for (var x = 0; x < _gridWidth; x++)
            {
                for (var z = 0; z < _gridHeight; z++)
                {
                    GridCell cell = Grid.GetGridObject(x, z);
                    if (!cell.IsWalkable) continue;
                    cell.GetComponent<GridCellVisual>().ChangeColorToWhite();
                }
            }

            if (!unitController.SelectedUnit.isMoving)
            { 
                List<GridCell> reachable = unitController.SelectedUnit._pathfinder.GetReachableCells((unitController.SelectedUnit.GridPosition.x, unitController.SelectedUnit.GridPosition.z));

                foreach (GridCell cell in reachable)
                {
                    cell.GetComponent<GridCellVisual>().ChangeColorToRed();
                }
            }
        }
    }

    private void Click()
    {
        var unitController = FindFirstObjectByType<UnitController>(); //temporary for testing
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray mouseRay = Camera.main.ScreenPointToRay(mousePos);

        if (!Physics.Raycast(mouseRay, out RaycastHit rayHit)) return;

        GameObject hitObject = rayHit.collider.gameObject;

        if (hitObject.TryGetComponent<GridCell>(out var _))
        {
            if (unitController.SelectedUnit != null)
            {
                int xPos = hitObject.GetComponent<GridCell>().X;
                int zPos = hitObject.GetComponent<GridCell>().Z;
                unitController.SelectedUnit.MoveUnit((xPos, zPos));
            }
            else
            {
                Debug.Log("No unit Selected");
            }
        }

        if (hitObject.TryGetComponent<GridUnit>(out _))
        {
            unitController.SelectedUnit = hitObject.GetComponent<GridUnit>();

           

        }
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
        _pathfinder = new(false, 3, _grid);

        List<GridCell> reachable = _pathfinder.GetReachableCells((xPos, zPos));

        foreach (GridCell cell in reachable)
        {
            cell.GetComponent<GridCellVisual>().ChangeColorToRed();
        }
        /*
        List<GridCell> path = _pathfinder.Search((0, 0), (xPos, zPos));

        if (path != null)
        {
            foreach (GridCell cell in path)
            {
                cell.GetComponent<GridCellVisual>().ChangeColorToRed();
            }
        }*/
    }
}
    
