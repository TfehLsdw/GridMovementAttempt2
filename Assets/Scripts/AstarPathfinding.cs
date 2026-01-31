using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class AstarPathfinding
{
    public static List<(int X, int Z)> FindPath((int X, int Z) startPoint, (int X, int Z) targetPoint, Grid2D<GridCell> grid = null)
    {
        grid ??= GridManager.Instance.Grid;

        GridCell startCell = grid.GetGridObject(startPoint.X, startPoint.Z);
        GridCell targetCell = grid.GetGridObject(targetPoint.X, targetPoint.Z);

        #region Validation Checks
        if (!grid.IsValidGridPosition(startPoint.X, startPoint.Z) || !grid.IsValidGridPosition(targetPoint.X, targetPoint.Z))
        {
            Debug.LogError("Start or target position is not a valid grid coordinate, exiting pathfinding and returning null");
            return null;
        }

        if (!targetCell.IsWalkable)
        {
            Debug.Log("target unable to be reached, returning null");
            return null;
        }
        #endregion

        startCell.CostG = 0;
        startCell.CostH = CalculateHcost(startCell, targetCell);

        List<GridCell> openSet = new()
        {
            startCell
        };

        List<GridCell> closedSet = new();

        while (openSet.Count > 0)
        {
            GridCell cell = GetCellWithLowestF(openSet);
            openSet.Remove(cell);
            closedSet.Add(cell);

            //Debug.Log($"processsing Cell {cell.name}");

            if (cell == targetCell)
            {
                //Debug.Log("reached target yoopdidoo");

                List<(int X, int Z)> path = ReconstructPath(cell);


                return path;
            }

            List<(int, int)> neighborCoordinates = GetNeighborCoordinates(cell.X, cell.Z, grid.GridWidth, grid.GridHeight);

            foreach ((int x, int z) in neighborCoordinates)
            {
                GridCell neighborCell = grid.GetGridObject(x, z);

                if (closedSet.Contains(neighborCell) || !neighborCell.IsWalkable) continue;

                int tentativeG = cell.CostG + neighborCell.MovementCost;

                if (tentativeG < neighborCell.CostG)
                {
                    neighborCell.CostG = tentativeG;
                    neighborCell.CostH = CalculateHcost(neighborCell, targetCell);

                    neighborCell.Parent = cell;
                }

                if (!openSet.Contains(neighborCell))
                {
                    openSet.Add(neighborCell);
                }
            }
        }

        Debug.LogError("something went wrong and the A* didn't finish properly");
        return null;
    }

    private static int CalculateHcost(GridCell cell, GridCell targetCell)
    { 
        //float worldDistance = Vector3.Distance(cell.transform.position, targetCell.transform.position);
        int gridDistance = Math.Abs(cell.X - targetCell.X) + Math.Abs(cell.Z - targetCell.Z);

        //float newH = gridDistance + worldDistance / 20;

        return gridDistance;

    }

    private static GridCell GetCellWithLowestF(List<GridCell> openSet)
    {
        GridCell lowestF = openSet[0];
        foreach (var cell in openSet)
        {
            if (cell.CostF < lowestF.CostF)
                lowestF = cell;
        }
        return lowestF;
    }

    private static List<(int X, int Z)> ReconstructPath(GridCell endCell)
    {
        List<(int X, int Z)> path = new();
        GridCell currentCell = endCell;

        while (currentCell != null)
        {
            path.Add((currentCell.X, currentCell.Z ));
            currentCell = currentCell.Parent;
        }

        path.Reverse();

        return path;
    }

    private static List<(int x, int z)> GetNeighborCoordinates(int cellX, int cellZ, int gridWidth, int gridHeight)
    {
        (int dirX, int dirZ)[] directions =
        {
            (-1, 0),
            (1, 0),
            (0, -1),
            (0, 1)
        };

        List<(int x, int z)> NeighborCoordinates = new();

        foreach ((int dirX, int dirZ) in directions)
        {
            int neighborX = cellX + dirX;
            int neighborZ = cellZ + dirZ;

            if ((neighborX < 0 || neighborX > gridWidth - 1) ||
                (neighborZ < 0 || neighborZ > gridHeight - 1)) continue;

            NeighborCoordinates.Add((neighborX, neighborZ));
        }

        return NeighborCoordinates;
    }

    private static void ResetAllAstarData(List<GridCell> openSet, List<GridCell> closedSet)
    {
        foreach (GridCell cell in openSet)
        {
            cell.ResetAstarData();
        }

        foreach (GridCell cell in openSet)
        {
            cell.ResetAstarData();
        }
    }
}