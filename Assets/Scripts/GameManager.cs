using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

/*
 * 
 mmap 坐标原点在左下角
 texture 相同
 */



public class GameManager : MonoSingleton<GameManager>
{
    private CursorState cursor = CursorState.Normal;
    public CursorState Cursor { get { return cursor; } }

    private BlockMaterial curMaterial = BlockMaterial.Empty;
    public BlockMaterial CurMaterial { get { return curMaterial; } set { curMaterial = value; } }

    public MeshRenderer Renderer;

    public readonly static float BlockSize = 0.1f;
    public static int size = 500;
    public static int targetResolution = 1080;
    public Camera currentCamera;

    private BlockMaterial[,] mmap;
    private BlockMaterial[,] bufferMap;
    public BlockMaterial[,] MMap { get { return mmap; } }
    private Texture2D texture;
    public Texture2D MapTexture { get { return texture; } }
    public Color[] pixels;

    public static readonly List<Color> matColorList = new List<Color>
    {
        new Color(0, 0, 0),
        Color.white,
        Color.yellow,
        Color.blue,
        new Color(0.89412f, 0.34510f, 0.12157f),
        new Color(0.61961f, 0.64314f, 0.67451f),
        Color.gray,

    };

    public static readonly Dictionary<BlockMaterial, int> matColorDict = new Dictionary<BlockMaterial, int>
    {
        {BlockMaterial.Empty,   0 },
        {BlockMaterial.Wall,    1 },
        {BlockMaterial.Sand,    2 },
        {BlockMaterial.Water,   3 },
        {BlockMaterial.Lava,    4 },
        {BlockMaterial.Stone,   5 },
        {BlockMaterial.Steam,   6 },
    };

    public static readonly Dictionary<BlockMaterial, float> matDensityDict = new Dictionary<BlockMaterial, float>
    {
        {BlockMaterial.Empty,   0.0f},
        {BlockMaterial.Wall,    0.0f},
        {BlockMaterial.Sand,    3.0f},
        {BlockMaterial.Water,   1.0f},
        {BlockMaterial.Lava,    2.0f},
        {BlockMaterial.Stone,   4.0f},
        {BlockMaterial.Steam,   0.1f},
    };

    public static float GetDensity(BlockMaterial mat)
    {
        if (matDensityDict.ContainsKey(mat)) return matDensityDict[mat];
        return 0.0f;
    }

    public static Color GetMaterialColor(BlockMaterial mat)
    {
        return matColorList[matColorDict[mat]];
    }

    public Color GetCurrentColor()
    {
        return matColorList[matColorDict[curMaterial]];
    }

    public void Start()
    {
        Camera.main.transform.position = new Vector3(0, 0, -10f);
        pixels = new Color[size * size];
        texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        mmap = new BlockMaterial[size, size];
        bufferMap = new BlockMaterial[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                ChangeBlockMat(i, j, BlockMaterial.Empty);
            }
        }
        texture.Apply();

        ChangeBlockMat(5, 8, BlockMaterial.Lava);
        ChangeBlockMat(5, 1, BlockMaterial.Wall);

    }

    public void Update()
    {
        ChangeCursor();
        UpdatePanel();
    }

    private void ChangeCursor()
    {
        if (Input.GetKey(KeyCode.S))
        {
            cursor = CursorState.Normal;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            cursor = CursorState.Draw;
        }
        else if (Input.GetKey(KeyCode.F))
        {
            cursor = CursorState.Erase;
        }
    }

    private void UpdatePanel()
    {
        TickBlock();

        Parallel.For(0, size, x =>
        {
            for (int y = 0; y < size; y++)
            {
                mmap[x, y] = bufferMap[x, y];
            }
        });

        if (Renderer.material.mainTexture != texture)
        {
            Renderer.material.mainTexture = texture;
        }
    }

    public void ChangeMaterial(Vector3 mousePos)
    {
        float radiusSq = CircleCursor.Instance.radius * CircleCursor.Instance.radius;
        int minx = Mathf.Max((int)((mousePos.x - CircleCursor.Instance.radius) / targetResolution * size), 0);
        int miny = Mathf.Max((int)((mousePos.y - CircleCursor.Instance.radius) / targetResolution * size), 0);
        int maxx = Mathf.Min((int)((mousePos.x + CircleCursor.Instance.radius) / targetResolution * size), size);
        int maxy = Mathf.Min((int)((mousePos.y + CircleCursor.Instance.radius) / targetResolution * size), size);

        for (int i = minx; i < maxx; i++)
        {
            for (int j = miny; j < maxy; j++)
            {
                float posx = (float)(i * targetResolution) / size - mousePos.x;
                float posy = (float)(j * targetResolution) / size - mousePos.y;
                if (posx * posx + posy * posy <= radiusSq)
                {
                    ChangeBlockMat(i, j, curMaterial);
                }
            }
        }
        texture.Apply();
    }

    public void ChangeBlockMat(int x, int y, BlockMaterial mat)
    {
        bufferMap[x, y] = mat;
        texture.SetPixel(x, y, GetMaterialColor(mat));
    }

    public void TickBlock()
    {
        bool isReverseY = Random.Range(0, 2) == 0;
        bool isReverseX = Random.Range(0, 2) == 0;

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                int y = i;
                int x = j;
                if (isReverseY)
                    y = size - i - 1;
                if (isReverseX)
                    x = size - j - 1;

                switch (mmap[x, y])
                {
                    case BlockMaterial.Sand:
                        // try move down    
                        if (TryMoveDown(x, y, BlockMaterial.Sand)) continue;
                        // random try move rightdown or leftdown
                        if (Random.Range(0, 2) == 0)
                        {
                            if (TryMoveLeftDown(x, y, BlockMaterial.Sand)) continue;
                            if (TryMoveRightDown(x, y, BlockMaterial.Sand)) continue;
                        }
                        else
                        {
                            if (TryMoveRightDown(x, y, BlockMaterial.Sand)) continue;
                            if (TryMoveLeftDown(x, y, BlockMaterial.Sand)) continue;
                        }
                        break;

                    case BlockMaterial.Water:
                        // try move down
                        if (TryMoveDown(x, y, BlockMaterial.Water)) continue;
                        // rightdown or leftdown
                        if (Random.Range(0, 2) == 0)
                        {
                            if (TryMoveLeftDown(x, y, BlockMaterial.Water)) continue;
                            if (TryMoveRightDown(x, y, BlockMaterial.Water)) continue;
                        }
                        else
                        {
                            if (TryMoveLeftDown(x, y, BlockMaterial.Water)) continue;
                            if (TryMoveRightDown(x, y, BlockMaterial.Water)) continue;
                        }
                        // left or right
                        if (Random.Range(0, 2) == 0)
                        {
                            if (TryMoveLeft(x, y, BlockMaterial.Water, Random.Range(0, 10))) continue;
                            if (TryMoveRight(x, y, BlockMaterial.Water, Random.Range(0, 10))) continue;
                        }
                        else
                        {
                            if (TryMoveRight(x, y, BlockMaterial.Water, Random.Range(0, 10))) continue;
                            if (TryMoveLeft(x, y, BlockMaterial.Water, Random.Range(0, 10))) continue;
                        }

                        // 相互作用
                        if (x != 0 && bufferMap[x - 1, y] == BlockMaterial.Lava)
                        {
                            ChangeBlockMat(x, y, BlockMaterial.Steam);
                            ChangeBlockMat(x - 1, y, BlockMaterial.Stone);
                        }
                        if (x != size - 1 && bufferMap[x + 1, y] == BlockMaterial.Lava)
                        {
                            ChangeBlockMat(x, y, BlockMaterial.Steam);
                            ChangeBlockMat(x + 1, y, BlockMaterial.Stone);
                        }
                        if (y != 0 && bufferMap[x, y - 1] == BlockMaterial.Lava)
                        {
                            ChangeBlockMat(x, y, BlockMaterial.Steam);
                            ChangeBlockMat(x, y - 1, BlockMaterial.Stone);
                        }
                        break;

                    case BlockMaterial.Lava:
                        // 重力作用
                        // try move down
                        if (TryMoveDown(x, y, BlockMaterial.Lava)) continue;
                        // rightdown or leftdown
                        if (Random.Range(0, 2) == 0)
                        {
                            if (TryMoveRightDown(x, y, BlockMaterial.Lava)) continue;
                            if (TryMoveLeftDown(x, y, BlockMaterial.Lava)) continue;
                        }
                        else
                        {
                            if (TryMoveLeftDown(x, y, BlockMaterial.Lava)) continue;
                            if (TryMoveRightDown(x, y, BlockMaterial.Lava)) continue;
                        }
                        // left or right
                        if (Random.Range(0, 2) == 0)
                        {
                            if (TryMoveLeft(x, y, BlockMaterial.Lava, Random.Range(0, 10))) continue;
                            if (TryMoveRight(x, y, BlockMaterial.Lava, Random.Range(0, 10))) continue;
                        }
                        else
                        {
                            if (TryMoveRight(x, y, BlockMaterial.Lava, Random.Range(0, 10))) continue;
                            if (TryMoveLeft(x, y, BlockMaterial.Lava, Random.Range(0, 10))) continue;
                        }

                        // 相互作用
                        if (x != 0 && bufferMap[x - 1, y] == BlockMaterial.Water)
                        {
                            ChangeBlockMat(x, y, BlockMaterial.Stone);
                            ChangeBlockMat(x - 1, y, BlockMaterial.Steam);
                        }
                        if (x != size - 1 && bufferMap[x + 1, y] == BlockMaterial.Water)
                        {
                            ChangeBlockMat(x, y, BlockMaterial.Stone);
                            ChangeBlockMat(x + 1, y, BlockMaterial.Steam);
                        }
                        if (y != 0 && bufferMap[x, y - 1] == BlockMaterial.Water)
                        {
                            ChangeBlockMat(x, y, BlockMaterial.Stone);
                            ChangeBlockMat(x, y - 1, BlockMaterial.Steam);
                        }

                        break;

                    case BlockMaterial.Steam:
                        // try move up
                        if (TryMoveUp(x, y, BlockMaterial.Steam)) continue;
                        // rightdown or leftdown
                        if (Random.Range(0, 2) == 0)
                        {
                            if (TryMoveRightUp(x, y, BlockMaterial.Steam)) continue;
                            if (TryMoveLeftUp(x, y, BlockMaterial.Steam)) continue;
                        }
                        else
                        {
                            if (TryMoveLeftUp(x, y, BlockMaterial.Steam)) continue;
                            if (TryMoveRightUp(x, y, BlockMaterial.Steam)) continue;
                        }
                        // left or right
                        if (Random.Range(0, 2) == 0)
                        {
                            if (TryMoveLeft(x, y, BlockMaterial.Steam, Random.Range(0, 10))) continue;
                            if (TryMoveRight(x, y, BlockMaterial.Steam, Random.Range(0, 10))) continue;
                        }
                        else
                        {
                            if (TryMoveRight(x, y, BlockMaterial.Steam, Random.Range(0, 10))) continue;
                            if (TryMoveLeft(x, y, BlockMaterial.Steam, Random.Range(0, 10))) continue;
                        }
                        break;

                    case BlockMaterial.Stone:
                        if (TryMoveDown(x, y, BlockMaterial.Stone)) continue;
                        break;
                }

            }
        }
        texture.Apply();
    }

    // 上
    public bool TryMoveUp(int x, int y, BlockMaterial mat)
    {
        if (y + 1 >= size)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        if (bufferMap[x, y + 1] == BlockMaterial.Empty ||
            bufferMap[x, y + 1] != BlockMaterial.Wall && GetDensity(mat) < GetDensity(bufferMap[x, y + 1]))
        {
            ChangeBlockMat(x, y, bufferMap[x, y + 1]);
            ChangeBlockMat(x, y + 1, mat);
            return true;
        }
        return false;
    }
    // 下
    public bool TryMoveDown(int x, int y, BlockMaterial mat)
    {
        if (y <= 0)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        if (bufferMap[x, y - 1] == BlockMaterial.Empty ||
            bufferMap[x, y - 1] != BlockMaterial.Wall && GetDensity(mat) > GetDensity(bufferMap[x, y - 1]))
        {
            ChangeBlockMat(x, y, bufferMap[x, y - 1]);
            ChangeBlockMat(x, y - 1, mat);
            return true;
        }
        return false;

    }
    // 左
    public bool TryMoveLeft(int x, int y, BlockMaterial mat, int RandomOffset = 0)
    {
        if (x - RandomOffset <= 0)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        int EndIndex = x - RandomOffset - 1;
        for (int i = x; i >= x - RandomOffset; i--)
        {
            if (bufferMap[i - 1, y] != BlockMaterial.Empty && bufferMap[i - 1, y] != mat)
            {
                EndIndex = i;
                break;
            }
        }

        if (bufferMap[EndIndex, y] == BlockMaterial.Empty)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            ChangeBlockMat(EndIndex, y, mat);
            return true;
        }
        return false;
    }
    // 右
    public bool TryMoveRight(int x, int y, BlockMaterial mat, int RandomOffset = 0)
    {
        if (x + RandomOffset + 1 >= size)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        int EndIndex = x + RandomOffset + 1;
        for (int i = x; i <= x + RandomOffset; i++)
        {
            if (bufferMap[i + 1, y] != BlockMaterial.Empty && bufferMap[i + 1, y] != mat)
            {
                EndIndex = i;
                break;
            }
        }
        if (bufferMap[EndIndex, y] == BlockMaterial.Empty)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            ChangeBlockMat(EndIndex, y, mat);
            return true;
        }
        return false;
    }
    // 左上
    public bool TryMoveLeftUp(int x, int y, BlockMaterial mat, int RandomOffset = 0)
    {
        if (x <= 0 || y + 1 >= size)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        if (bufferMap[x - 1, y + 1] == BlockMaterial.Empty ||
            bufferMap[x - 1, y + 1] != BlockMaterial.Empty && GetDensity(mat) < GetDensity(bufferMap[x - 1, y + 1]))
        {
            ChangeBlockMat(x, y, bufferMap[x - 1, y + 1]);
            ChangeBlockMat(x - 1, y + 1, mat);
            return true;
        }
        return false;
    }
    // 右上
    public bool TryMoveRightUp(int x, int y, BlockMaterial mat, int RandomOffset = 0)
    {
        if (x + 1 >= size || y + 1 >= size)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        if (bufferMap[x + 1, y + 1] == BlockMaterial.Empty ||
            bufferMap[x + 1, y + 1] != BlockMaterial.Wall && GetDensity(mat) < GetDensity(bufferMap[x + 1, y + 1]))
        {
            ChangeBlockMat(x, y, bufferMap[x + 1, y + 1]);
            ChangeBlockMat(x + 1, y + 1, mat);
            return true;
        }
        return false;
    }
    // 左下
    public bool TryMoveLeftDown(int x, int y, BlockMaterial mat, int RandomOffset = 0)
    {
        if (x <= 0 || y <= 0)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        if (bufferMap[x - 1, y - 1] == BlockMaterial.Empty ||
            bufferMap[x - 1, y - 1] != BlockMaterial.Wall && GetDensity(mat) > GetDensity(bufferMap[x - 1, y - 1]))
        {
            ChangeBlockMat(x, y, bufferMap[x - 1, y - 1]);
            ChangeBlockMat(x - 1, y - 1, mat);
            return true;
        }
        return false;
    }
    // 右下
    public bool TryMoveRightDown(int x, int y, BlockMaterial mat, int RandomOffset = 0)
    {
        if (x + 1 >= size || y <= 0)
        {
            ChangeBlockMat(x, y, BlockMaterial.Empty);
            return true;
        }
        if (bufferMap[x + 1, y - 1] == BlockMaterial.Empty ||
            bufferMap[x + 1, y - 1] != BlockMaterial.Wall && GetDensity(mat) > GetDensity(bufferMap[x + 1, y - 1]))
        {
            ChangeBlockMat(x, y, bufferMap[x + 1, y - 1]);
            ChangeBlockMat(x + 1, y - 1, mat);
            return true;
        }
        return false;
    }
}
