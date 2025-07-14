using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    private bool isDraging = false;
    public bool IsDraging { get { return isDraging; } }

    private CursorState cursor = CursorState.Normal;
    public CursorState Cursor { get { return cursor; } }

    private BlockMaterial curMaterial = BlockMaterial.Empty;
    public BlockMaterial CurMaterial { get { return curMaterial; } set { curMaterial = value; } }

    public static readonly List<Color> matColorList = new List<Color>
    {
        new Color(0, 0, 0),
        Color.white,
        Color.yellow,
        Color.blue,
        new Color(0.89412f, 0.34510f, 0.12157f),
        new Color(0.61961f, 0.64314f, 0.67451f),
    };

    public static readonly Dictionary<BlockMaterial, int> matColorDict = new Dictionary<BlockMaterial, int>
    {
        {BlockMaterial.Empty,   0 },
        {BlockMaterial.Wall,    1 },
        {BlockMaterial.Sand,    2 },
        {BlockMaterial.Water,   3 },
        {BlockMaterial.Lava,    4 },
        {BlockMaterial.Stone,   5 },
    };

    public static Color GetMaterialColor(BlockMaterial mat)
    {
        return matColorList[matColorDict[mat]];
    }

    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDraging = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDraging = false;
        }

        ChangeCursor();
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

}
