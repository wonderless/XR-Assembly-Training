using UnityEngine;

public class DraggablePiece : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private float zDistance;
    public int pieceID;
    public bool isPlaced = false;

    void OnMouseDown()
    {
        if (isPlaced) return;
        isDragging = true;
        zDistance = Camera.main.WorldToScreenPoint(transform.position).z;
        offset = transform.position - GetMouseWorldPos();
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            transform.position = GetMouseWorldPos() + offset;
        }
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = zDistance;
        return Camera.main.ScreenToWorldPoint(mousePos);
    }
}