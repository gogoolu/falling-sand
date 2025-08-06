using UnityEngine;

public class Panel : MonoBehaviour
{
    public MeshRenderer Renderer { get { return GetComponent<MeshRenderer>(); } }
    public Texture2D texture;
    private void Awake()
    {
        texture = new Texture2D(GameManager.size, GameManager.size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        int size = GameManager.size;
        float scaleFactor = 2.0f;
        transform.localScale = new Vector3(size * scaleFactor, size * scaleFactor, 1f);
        Camera.main.orthographicSize = (size * scaleFactor) / 2f;
    }

    void Start()
    {

    }

    public void OnMouseDrag()
    {
        if (GameManager.Instance.Cursor == CursorState.Draw)
        {
            Vector3 screenPos = Input.mousePosition;
            GameManager.Instance.ChangeMaterial(screenPos);
        }
    }

    public void OnMouseDown()
    {
        if (GameManager.Instance.Cursor == CursorState.Draw)
        {
            Vector3 screenPos = Input.mousePosition;
            GameManager.Instance.ChangeMaterial(screenPos);
        }
    }
}
