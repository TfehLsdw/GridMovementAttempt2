using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class GridUnit : MonoBehaviour
{
    private bool _canMoveDiagonals = false;
    private int _maxMovement = 5;
    private float _speed = 3.0f;
    public Pathfinder _pathfinder; //public for now for testing
    public (int x, int z) GridPosition = (0, 0); //this is kinda bad but technical debt be damned

   // public int xPos = 0;
   // public int zPos = 0;

    public bool isMoving = false;

    public void Init(int startX, int startZ, bool canMoveDiagonals, int maxMovement, float speed)
    {
        _canMoveDiagonals = canMoveDiagonals;
        _maxMovement = maxMovement;
        _speed = speed;
        GridPosition = (startX, startZ);

        _pathfinder = new(_canMoveDiagonals, maxMovement);

    }
    
    public void MoveUnit((int, int) targetCoords)
    {
        List<GridCell> cellPath = _pathfinder.Search(GridPosition, targetCoords);
        List<Vector3> vector3Path = _pathfinder.ConvertCellPathToVector3(cellPath);
        StartCoroutine(MoveAlongPath(vector3Path, targetCoords));

        IEnumerator MoveAlongPath(List<Vector3> path, (int, int) targetCoords)
        {
            if (isMoving == true)
            {
                Debug.LogWarning("Cannot start another movement while one is already in progress");
                yield break;
            }

            if (path.Count > _maxMovement + 1) // +1 because the path considers the current tile as part of it
            {
                Debug.LogWarning("Movement path exceeded max unit movement, cannot move unit");
                yield break;
            }
            Debug.Log("Unit movement started");
            isMoving = true;

            foreach (var nextVectorPos in path)
            {
                while (Vector3.Distance(transform.position, nextVectorPos) >= 0.01f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, nextVectorPos, _speed * Time.deltaTime);
                    yield return null;
                }
            }
            isMoving = false;
            GridPosition = targetCoords;
            Debug.Log("Unit movement ended");
        }
    }
}
