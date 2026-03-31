using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class Pathfinder
{
    private readonly bool _allowDiagonals = false;
    private readonly GridManager _gridManager = GridManager.Instance;
    private readonly Grid2D<GridCell> _grid;
    private readonly int _maxMovement;

    public Pathfinder(bool allowDiagonals, int maxMovement, Grid2D<GridCell> grid = null)
    {
        _allowDiagonals = allowDiagonals;
        _maxMovement = maxMovement;

        grid ??= _gridManager.Grid;
        _grid = grid;
    } 

    public List<GridCell> Search((int X, int Z) startPoint, (int X, int Z) endPoint) //This is kind of awkward but oh well it can be polished later
    {
        GridCell startCell = _grid.GetGridObject(startPoint.X, startPoint.Z);
        GridCell endCell = _grid.GetGridObject(endPoint.X, endPoint.Z);

        
        if (!_grid.IsValidGridPosition(startPoint.X, startPoint.Z) || !_grid.IsValidGridPosition(endPoint.X, endPoint.Z)) //validation
        {
            Debug.LogError("Start or target position is not a valid grid point, exiting pathfinding");
            return null;
        }

        if (!endCell.IsWalkable) //early exit
        {
            Debug.Log("target unable to be reached, exiting pathfinding");
            return null;
        }


        #region Algorithm Setup
        startCell.CostG = 0;
        startCell.CostH = CalculateHcost(startCell, endCell);

        List<GridCell> openSet = new()
        {
            startCell
        };
        HashSet<GridCell> closedSet = new();

        List<GridCell> path = new();

        bool pathFound = false;
        #endregion

        while (openSet.Count > 0)
        {
            GridCell currentCell = GetCellWithLowestF(openSet);
            
            if (currentCell == endCell)
            {
                pathFound = true;
                path = ConstructPath(endCell);
                break;
            }

            openSet.Remove(currentCell);
            closedSet.Add(currentCell);

            foreach (GridCell neighborCell in GetNeighborList(currentCell))
            {
                if (closedSet.Contains(neighborCell) || !neighborCell.IsWalkable) continue;

                ProcessNeighborCell(currentCell, neighborCell);
            }
        }

        ResetAllCellsPathfindingData(openSet, closedSet);

        if (!pathFound)
        {
            Debug.Log("A* path not found");
            return null;
        }

        return path;

        #region Search Method Helpers
        GridCell GetCellWithLowestF(List<GridCell> openSet)
        {
            GridCell lowestF = openSet[0];
            foreach (var cell in openSet)
            {
                if (cell.CostF < lowestF.CostF)
                    lowestF = cell;
            }
            return lowestF;
        }

        void ProcessNeighborCell(GridCell currentCell, GridCell neighborCell) //I dont much like this method but I dont want to bother refactoring it now
        {
            float tentativeG = currentCell.CostG + neighborCell.MovementCost;

            //penalties for picking better paths, this is kinda messy and only works when diagonals are disabled so its temporary until i figure out a better solution
            if (!_allowDiagonals)
            {
                //add a penalty for picking a path with a longer trajectory in terms of how far a cell is
                float totalPathWorldDistance = Vector3.Distance(startCell.transform.position, endCell.transform.position);
                float worldDistanceTravelledFraction = Vector3.Distance(neighborCell.transform.position, endCell.transform.position) / totalPathWorldDistance;
                tentativeG += worldDistanceTravelledFraction * 0.5f;

                //random penalty to randomize the paths a bit, 
                tentativeG += UnityEngine.Random.Range(0f, 0.5f);
            }

            //add a penalty here for going in the same direction more than 3 times in a row

            //1 check the most recent cell
            //2 if it doesnt have a parent, ignore it
            //3 if it does have a parent, check which direction that parent is
            //4 if the parent direction matches the previous direction add one to the straightCount, if not, reset straightCount to 0
            //5 if the straightCount reaches 4 break
            //6 add a fraction of 0.2 to straightPenalty depending on how many straights in a row exist in the path
            //7 average out the penalties depending on weight

            if (tentativeG < neighborCell.CostG)
            {
                neighborCell.CostG = tentativeG;
                neighborCell.CostH = CalculateHcost(neighborCell, endCell);

                neighborCell.Parent = currentCell;
            }

            if (!neighborCell.Discovered)
            {
                openSet.Add(neighborCell);
                neighborCell.Discovered = true;
            }
        }

        float CalculateHcost(GridCell cell, GridCell targetCell)
        {
            float valH;
            valH = Math.Abs(cell.X - targetCell.X) + Math.Abs(cell.Z - targetCell.Z);
            
            if (_allowDiagonals) valH = Math.Max(Math.Abs(cell.X - targetCell.X), Math.Abs(cell.Z - targetCell.Z));

            return valH;
        }



        List<GridCell> ConstructPath(GridCell cell)
        {
            List<GridCell> path = new();

            while (cell != null)
            {
                path.Add((cell));
                cell = cell.Parent;
            }

            path.Reverse();

            return path;
        }
        #endregion
    }

    public List<GridCell> GetReachableCells((int X, int Z) startPoint)
    {
        #region Algorithm Setup
        GridCell startCell = _grid.GetGridObject(startPoint.X, startPoint.Z);

        startCell.CostG = 0;

        List<GridCell> openSet = new()
        {
            startCell
        };

        HashSet<GridCell> closedSet = new();
        #endregion

        while (openSet.Count > 0)
        {
            GridCell currentCell = openSet[0];

            openSet.Remove(currentCell);
            closedSet.Add(currentCell);

            foreach (GridCell neighborCell in GetNeighborList(currentCell))
            {
                if (closedSet.Contains(neighborCell) || !neighborCell.IsWalkable) continue;

                float tentativeG = currentCell.CostG + neighborCell.MovementCost;

                if (tentativeG > _maxMovement) continue;

                if (tentativeG < neighborCell.CostG)
                {
                    neighborCell.CostG = tentativeG;
                    neighborCell.Parent = currentCell;
                }

                if (!neighborCell.Discovered)
                {
                    openSet.Add(neighborCell);
                    neighborCell.Discovered = true;
                }
            }
        }

        ResetAllCellsPathfindingData(openSet, closedSet);

        return closedSet.ToList();
    }

    public List<Vector3> ConvertCellPathToVector3(List<GridCell> cellPath)
    {
        List<Vector3> vectorList = new();

        foreach (var cell in cellPath)
        {
            vectorList.Add(_grid.GetWorldPosition(cell.X, cell.Z, 0.55f));
        }
        return vectorList;
    }

    //helpers
    private List<GridCell> GetNeighborList(GridCell cell)
    {
        List<(int dirX, int dirZ)> directions = new()
            {
                (-1, 0),
                (1, 0),
                (0, -1),
                (0, 1)
            };

        if (_allowDiagonals)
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

            if (!_grid.IsValidGridPosition(neighborX, neighborZ)) continue;

            GridCell neighborCell = _grid.GetGridObject(neighborX, neighborZ);
            //Debug.Log(neighborCell.name);
            Neighbors.Add(neighborCell);
        }

        return Neighbors;
    }

    private void ResetAllCellsPathfindingData(List<GridCell> openSet, HashSet<GridCell> closedSet)
    {
        foreach (GridCell cell in openSet)
        {
            cell.ResetPathfindingData();
        }

        foreach (GridCell cell in closedSet)
        {
            cell.ResetPathfindingData();
        }
    }
}