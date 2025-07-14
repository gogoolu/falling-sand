using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private float size = 1.0f;
    [SerializeField] private Color color = Color.white;

    public SpriteRenderer Renderer { get { return GetComponent<SpriteRenderer>(); } }

    public float Size { get { return size; } set { size = value; } }
    public Vector2Int pos;
    private BlockMaterial material;
    public BlockMaterial Material
    {
        get
        {
            return material;
        }
        set
        {
            material = value;
            Renderer.color = GameManager.GetMaterialColor(material);
        }
    }

    public void Awake()
    {
        GetComponent<SpriteRenderer>().color = color;
    }

    private void OnMouseEnter()
    {
        if (GameManager.Instance.IsDraging && GameManager.Instance.Cursor == CursorState.Draw)
        {
            ChangeMaterial();
        }
    }

    private void OnMouseDown()
    {
        if (GameManager.Instance.Cursor == CursorState.Draw)
        {
            ChangeMaterial();
        }
    }

    private void ChangeMaterial()
    {
        Material = GameManager.Instance.CurMaterial;
    }
}
