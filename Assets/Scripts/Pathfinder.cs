using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEditor;
using UnityEngine;

public class Pathfinder
{
    private readonly bool _allowDiagonals = false;
    private readonly GridManager _gridManager;
    private readonly Grid2D<GridCell> _grid;

    public Pathfinder(bool allowDiagonals, Grid2D<GridCell> grid = null)
    {
        _allowDiagonals = allowDiagonals;
        _gridManager = GridManager.Instance;

        grid ??= _gridManager.Grid;
        _grid = grid;
    } 

    public List<GridCell> Search(Point startPoint, Point endPoint)
    {
        //The start of the algorithm is kind of awkward but oh well
        GridCell startCell = _grid.GetGridObject(startPoint.X, startPoint.Y);
        GridCell endCell = _grid.GetGridObject(endPoint.X, endPoint.Y);

        #region Validation Checks
        if (!_grid.IsValidGridPosition(startPoint.X, startPoint.Y) || !_grid.IsValidGridPosition(endPoint.X, endPoint.Y))
        {
            Debug.LogError("Start or target position is not a valid grid point, exiting pathfinding");
            return null;
        }

        if (!endCell.IsWalkable)
        {
            Debug.Log("target unable to be reached, exiting pathfinding");
            return null;
        }
        #endregion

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

            MoveToClosedSet(currentCell);

            foreach (GridCell neighborCell in GetNeighbors(currentCell))
            {
                if (closedSet.Contains(neighborCell) || !neighborCell.IsWalkable) continue;

                ProcessNeighborCell(currentCell, neighborCell);
            }
        }

        ResetCellsAstarData(openSet, closedSet);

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

        void MoveToClosedSet(GridCell cell)
        {
            openSet.Remove(cell);
            closedSet.Add(cell);
        }

        List<GridCell> GetNeighbors(GridCell cell)
        {
            return _gridManager.GetCellNeighbors(cell, _allowDiagonals);
        }

        void ProcessNeighborCell(GridCell currentCell, GridCell neighborCell)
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

        void ResetCellsAstarData(List<GridCell> openSet, HashSet<GridCell> closedSet)
        {
            foreach (GridCell cell in openSet)
            {
                cell.ResetAstarData();
            }

            foreach (GridCell cell in closedSet)
            {
                cell.ResetAstarData();
            }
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
    /* public List<GridCell> GetReachableTiles(Point startPoint)
    {
        
    }*/
}