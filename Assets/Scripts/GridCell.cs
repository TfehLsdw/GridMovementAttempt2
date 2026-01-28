using UnityEngine;

public class GridCell : MonoBehaviour
{
    public int x = 0;
    public int z = 0;
    public void Init(int xIndex, int zIndex)
    {
        x = xIndex;
        z = zIndex;
    }
}
