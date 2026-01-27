using System;
using UnityEngine;

/// <summary>
/// 2D grid that exists strictly on the XZ plane.<br/>
/// Grid width -> X axis,
/// Grid height -> Z axis.<br/>
/// Optional depth offset -> Y axis.
/// </summary>
public class Grid2D<TGridObject>
{
    #region General Notes

    // Constructor Func syntax examples:
    // Examples using a class named GridCell, requiring 2 ints to create, with optional reference to the grid.
    //// When creating instnaces of GridCell class (that do not require their position in the grid): () => new GridCell().
    //// When creating instances of GridCell class (without reference to the grid): (int x, int y) => new GridCell(x, y).
    //// When creating instances of GridCell class (with reference to the grid): (Grid2D<GridCell> g, int x, int y) => new GridCell(g, x, y).

    #endregion

	#region Variables

	public event EventHandler<OnGridObjectChangedEventArgs> OnGridObjectChanged;

	public class OnGridObjectChangedEventArgs : EventArgs
	{
		public int WidthPosition;
		public int HeightPosition;
	}

	private readonly int _gridWidth;
	private readonly int _gridHeight;
	private readonly float _cellSize;
	private readonly float _cellSpacing;
	private readonly Vector3 _originPosition;
	private readonly TGridObject[,] _gridArray;

	#endregion

	#region Properties

	public int GridWidth => _gridWidth;
	public int GridHeight => _gridHeight;
	public float CellSize => _cellSize;
	public float CellSpacing => _cellSpacing;
	public Vector3 OriginPosition => _originPosition;

	#endregion

	#region Constructors

    /// <summary>
    /// Constructor for basic types (bool, int, string, enum, etc...).
    /// </summary>
    /// <param name="gridWidth"></param>
    /// <param name="gridHeight"></param>
    /// <param name="originPosition"></param>
    /// <param name="cellSize"></param>
    /// <param name="cellSpacing"></param>
	public Grid2D(int gridWidth, int gridHeight, Vector3 originPosition, float cellSize = 1f, float cellSpacing = 0f)
	{
		_gridWidth = gridWidth;
		_gridHeight = gridHeight;
		_cellSize = cellSize;
		_cellSpacing = cellSpacing;
		_originPosition = originPosition;

		_gridArray = new TGridObject[gridWidth, gridHeight];
	}

    /// <summary>
    /// Constructor for complex types (custom class instances) that do not require a reference to the grid OR position references.<br/><br/>
    /// Func syntax: () => new TGridObject();.
    /// </summary>
    /// <param name="gridWidth"></param>
    /// <param name="gridHeight"></param>
    /// <param name="originPosition"></param>
    /// <param name="createGridObject"></param>
    /// <param name="cellSize"></param>
    /// <param name="cellSpacing"></param>
    public Grid2D(int gridWidth, int gridHeight, Vector3 originPosition, Func<TGridObject> createGridObject, float cellSize = 1f, float cellSpacing = 0f)
        : this(gridWidth, gridHeight, originPosition, cellSize, cellSpacing)
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                _gridArray[x, y] = createGridObject();
            }
        }
    }

    /// <summary>
    /// Constructor for complex types (custom class instances) without reference to the grid.<br/><br/>
    /// Func syntax: (x, y) => new TGridObject();.
    /// </summary>
    /// <param name="gridWidth"></param>
    /// <param name="gridHeight"></param>
    /// <param name="originPosition"></param>
    /// <param name="createGridObject"></param>
    /// <param name="cellSize"></param>
    /// <param name="cellSpacing"></param>
	public Grid2D(int gridWidth, int gridHeight, Vector3 originPosition, Func<int, int, TGridObject> createGridObject, float cellSize = 1f, float cellSpacing = 0f)
		: this(gridWidth, gridHeight, originPosition, cellSize, cellSpacing)
	{
		for (int x = 0; x < gridWidth; x++)
		{
			for (int z = 0; z < gridHeight; z++)
			{
				_gridArray[x, z] = createGridObject(x, z);
			}
		}
	}

    /// <summary>
    /// Constructor for complex types (custom class instances) with reference to the grid.<br/><br/>
    /// Func syntax: (g, x, y) => new TGridObject(g, x, y);.
    /// </summary>
    /// <param name="gridWidth"></param>
    /// <param name="gridHeight"></param>
    /// <param name="originPosition"></param>
    /// <param name="createGridObject"></param>
    /// <param name="cellSize"></param>
    /// <param name="cellSpacing"></param>
	public Grid2D(int gridWidth, int gridHeight, Vector3 originPosition, Func<Grid2D<TGridObject>, int, int, TGridObject> createGridObject,	float cellSize = 1f, float cellSpacing = 0f)
		: this(gridWidth, gridHeight, originPosition, cellSize, cellSpacing)
	{
		for (int x = 0; x < gridWidth; x++)
			{
				for (int z = 0; z < gridHeight; z++)
				{
					_gridArray[x, z] = createGridObject(this, x, z);
				}
			}
	}

	#endregion

	#region Validation

    /// <summary>
    /// Returns true if the signature values correspond to a valid position on the grid.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <returns></returns>
	public bool IsValidGridPosition(int x, int z)
	{
		return x >= 0 && x < _gridWidth && z >= 0 && z < _gridHeight;
	}

    /// <summary>
    /// Returns true if the signature value corresponds to a valid position on the grid.
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
	public bool IsValidGridPosition(Vector2Int position) => IsValidGridPosition(position.x, position.y);

    /// <summary>
    /// Returns true if the signature worldPosition corresponds to a valid position on the grid.
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <returns></returns>
	public bool IsValidGridPosition(Vector3 worldPosition)
	{
		GetGridIndices(worldPosition, out int x, out int z);
		return IsValidGridPosition(x, z);
	}

	#endregion

	#region World <-> Grid Conversion

    /// <summary>
    /// Outputs the int values of the gridCell corresponding to the signature worldPosition.
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <param name="x"></param>
    /// <param name="z"></param>
	public void GetGridIndices(Vector3 worldPosition, out int x, out int z)
	{
		Vector3 local = worldPosition - _originPosition;
		float step = _cellSize + Mathf.Max(0f, _cellSpacing);

		x = Mathf.FloorToInt(local.x / step);
		z = Mathf.FloorToInt(local.z / step);
	}

    /// <summary>
    /// Returns the int values of the gridCell corresponding to the signature worldPosition as a Vector2Int instance.
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <returns></returns>
	public Vector2Int GetGridIndicesVector(Vector3 worldPosition)
	{
		GetGridIndices(worldPosition, out int x, out int z);
		return new Vector2Int(x, z);
	}

    /// <summary>
    /// Returns the world position of the gridCell corresponding to the signature values.<br/>
    /// the returned position represents the bottom-left corner of the gridCell.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <param name="heightOffset"></param>
    /// <returns></returns>
	public Vector3 GetWorldPosition(int x, int z, float heightOffset = 0f)
	{
		Vector3 position = new Vector3(x, 0f, z) * _cellSize;

		if (_cellSpacing > 0f)
		{
			position += new Vector3(x * _cellSpacing, 0f, z * _cellSpacing);
		}

		position += _originPosition;

		if (heightOffset != 0f)
		{
			position.y += heightOffset;
		}

		return position;
	}

    /// <summary>
    /// Returns the worldPosition of the gridCell corresponding to the signature values.<br/>
    /// The returned position represents the center of the gridCell.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <param name="heightOffset"></param>
    /// <returns></returns>
	public Vector3 GetCellCenterWorldPosition(int x, int z, float heightOffset = 0f)
	{
		return GetWorldPosition(x, z, heightOffset) + new Vector3(_cellSize * 0.5f, 0f, _cellSize * 0.5f);
	}

	#endregion

	#region Grid Object Access

    /// <summary>
    /// Assigns the signature value to the gridCell corresponding to the signature xz values.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <param name="value"></param>
    /// <returns></returns>
	public bool SetGridObject(int x, int z, TGridObject value)
	{
		if (!IsValidGridPosition(x, z)) return false;

		_gridArray[x, z] = value;
		TriggerGridObjectChanged(x, z);
		return true;
	}

    /// <summary>
    /// Assigns the signature values to the gridCell corresponding to the signature position.
    /// </summary>
    /// <param name="position"></param>
    /// <param name="value"></param>
    /// <returns></returns>
	public bool SetGridObject(Vector2Int position, TGridObject value) => SetGridObject(position.x, position.y, value);

    /// <summary>
    /// Assigns the signature value to the gridCell corresponding to the signature worldPosition.
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <param name="value"></param>
    /// <returns></returns>
	public bool SetGridObject(Vector3 worldPosition, TGridObject value)
	{
		GetGridIndices(worldPosition, out int x, out int z);
		return SetGridObject(x, z, value);
	}

    /// <summary>
    /// Returns the gridObject corresponding to the signature values.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <returns></returns>
	public TGridObject GetGridObject(int x, int z)
	{
		return IsValidGridPosition(x, z) ? _gridArray[x, z] : default;
	}

    /// <summary>
    /// Returns the gridObject corresponding to the signature value.
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
	public TGridObject GetGridObject(Vector2Int position) => GetGridObject(position.x, position.y);

    /// <summary>
    /// Returns the gridObject corresponding to the signature worldPosition.
    /// </summary>
    /// <param name="worldPosition"></param>
    /// <returns></returns>
	public TGridObject GetGridObject(Vector3 worldPosition)
	{
		GetGridIndices(worldPosition, out int x, out int z);
		return GetGridObject(x, z);
	}

	#endregion

	#region Events

    /// <summary>
    /// Triggers the OnGridObjectChanged event with the signature xz values.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
	private void TriggerGridObjectChanged(int x, int z)
	{
		OnGridObjectChanged?.Invoke(this, new OnGridObjectChangedEventArgs { WidthPosition = x,	HeightPosition = z });
	}

	#endregion
}
