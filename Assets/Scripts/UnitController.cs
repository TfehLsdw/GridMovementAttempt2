using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitController : MonoBehaviour
{
    [SerializeField] private GridUnit _unitPrefab;

    private readonly GridManager _gridManager = GridManager.Instance;
    private List<GridUnit> _unitList;

    public GridUnit SelectedUnit = null; //TEMPORARILY PUBLIC FOR TESTING PURPOSES

    private void Start()     
    {       
        _unitList = new();

        SpawnUnit(1, 1, false, 5, 6f);
        SpawnUnit(0, 0, true, 2, 3f); 



        /*
        StartCoroutine(DoSomethingAfterDelay());
        StartCoroutine(DoSomethingAfterDelay2());

        
        IEnumerator DoSomethingAfterDelay()
        {
            yield return new WaitForSeconds(2f);
            _unitList[0].MoveUnit((3, 3));
        }
        
        IEnumerator DoSomethingAfterDelay2()
        {
            yield return new WaitForSeconds(4f);
            _unitList[1].MoveUnit((2, 2));
        }*/
    }

    private void SpawnUnit(int startX, int startZ, bool canMoveDiagonals, int maxMovement, float speed)
    {
        float gridHeightOffset = 0.55f; //insert logic to dynamically calculate the offset here but for now this will do
        Vector3 newUnitWorldPos = _gridManager.Grid.GetWorldPosition(startX, startZ, gridHeightOffset);
        
        GridUnit unit = Instantiate(_unitPrefab, newUnitWorldPos, Quaternion.identity);
        unit.Init(startX, startZ, canMoveDiagonals, maxMovement, speed);
        _unitList.Add(unit);
    }
}
/*
        
        StartCoroutine(DoSomethingAfterDelay());
        //StartCoroutine(DoSomethingAfterDelay2());

        IEnumerator DoSomethingAfterDelay()
        {
            yield return new WaitForSeconds(2f);
            _unitList[0].MoveUnit((3, 3));
        }
        /*
        IEnumerator DoSomethingAfterDelay2()
        {
            yield return new WaitForSeconds(4f);
            _unitList[1].MoveUnit((2, 2));
        }*/