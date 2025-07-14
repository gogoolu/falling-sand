using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBlockCell : MonoBehaviour
{
    public TMP_Text text;
    private BlockMaterial material = BlockMaterial.Empty;
    public BlockMaterial Material
    {
        get { return material; }
        set
        {
            material = value;
            text.SetText(material.ToString());
        }
    }

    private void Start()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(() => { GameManager.Instance.CurMaterial = Material; });
    }
}
