using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int _gridWidth = 5;
    [SerializeField] private int _gridHeight = 5;
    [SerializeField] private float _cellSpacing = 0.1f; //make it affect camera
    [SerializeField] private float _cellSize = 1f; //make it affect cell size
    [SerializeField] private float _heightOffset = 0f;
    [SerializeField] private GridCell _cellPrefab;

    //SPLIT LATER 2
    /*
    [Header("Unit Settings")]
    [SerializeField] private GridUnit _unitPrefab;
    private GridUnit _spawnedUnit;
    */

    private Vector3 _gridOrigin = Vector3.zero;
    private Grid2D<GridCell> _grid;

    private void Awake()
    {
        //grid
        _grid = new(_gridWidth, _gridHeight, _gridOrigin, _cellSize, _cellSpacing);
        InstantiateGrid();

        //unit SPLIT LATER 2
        /*
        Vector3 unitPos = _grid.GetWorldPosition(0, 0);
        unitPos.y = 0.55f; //magic number for now that makes the bottom of the unit touch the cell
        _spawnedUnit = Instantiate(_unitPrefab, unitPos, Quaternion.identity);*/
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

                string cellName = ($"cell{x}_{z}");
                cell.name = cellName;
                cell.Init(x, z);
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

        int xPos = hitObject.GetComponent<GridCell>().x;
        int zPos = hitObject.GetComponent<GridCell>().z;

        //TEMP TELEPORTING LOGIC, POSSIBLY DELETE ENTIRELY
        /*
        Vector3 newUnitPos = _grid.GetWorldPosition(xPos, zPos);
        newUnitPos.y = 0.55f;

        _spawnedUnit.transform.position = newUnitPos;*/
        Debug.Log(hitObject.name);
    }
}
