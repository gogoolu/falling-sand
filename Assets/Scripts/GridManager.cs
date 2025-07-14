using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int width;
    [SerializeField] private int height;

    [SerializeField] private GameObject tilePrefab;

    [SerializeField] private Transform CameraTransform;

    public Tile PrefabTile { get { return tilePrefab.GetComponent<Tile>(); } }

    private void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var tile = Instantiate(tilePrefab, new Vector3(x, y) * PrefabTile.Size, Quaternion.identity);
                tile.name = $"Tile{x} {y}";
                tile.GetComponent<Tile>().pos = new Vector2Int(x, y);
            }
        }
        CameraTransform.position += new Vector3(width, height, 0) / 2 * PrefabTile.Size;
    }
}
