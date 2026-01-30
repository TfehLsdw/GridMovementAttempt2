using UnityEngine;

public class GridCellVisual : MonoBehaviour
{
    [SerializeField] MeshRenderer _meshRenderer;

    //temporary color change methods
    public void ChangeColorToWhite()
    {
        _meshRenderer.material.color = Color.white;
    }
    public void ChangeColorToRed()
    {
        _meshRenderer.material.color = Color.red;
    }

    public void ChangeColorToOrange()
    {
        _meshRenderer.material.color = Color.orange;
    }

    public void ChangeColorToGreen()
    {
        _meshRenderer.material.color = Color.green;
    }
}
