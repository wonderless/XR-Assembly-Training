using UnityEngine;

public class AssemblyZone : MonoBehaviour
{
    public int requiredPieceID;
    public bool isCompleted = false;
    private Material zoneMaterial;
    private Color originalColor;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;
    private AssemblyManager manager;

    void Start()
    {
        zoneMaterial = GetComponent<Renderer>().material;
        originalColor = zoneMaterial.color;
        manager = FindObjectOfType<AssemblyManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        DraggablePiece piece = other.GetComponent<DraggablePiece>();
        if (piece == null) return;

        if (piece.pieceID == requiredPieceID)
        {
            zoneMaterial.color = correctColor;
            isCompleted = true;
            piece.isPlaced = true;
            piece.transform.position = new Vector3(
                transform.position.x,
                transform.position.y + 0.6f,
                transform.position.z
            );
        }
        else
        {
            zoneMaterial.color = wrongColor;
            if (manager != null)
                manager.RegisterError();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (isCompleted)
        {
            zoneMaterial.color = correctColor;
        } 
        else
        {
            if (zoneMaterial != null)
                zoneMaterial.color = originalColor;
        }
    }

    public void Reset()
    {
        isCompleted = false;
        if (zoneMaterial != null)
            zoneMaterial.color = originalColor;
    }
}