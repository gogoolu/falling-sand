using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class UIBlockCellList : MonoBehaviour
{
    [SerializeField] public GameObject Content;
    private async void Start()
    {
        await InitBlockCellList();
    }

    private async Task InitBlockCellList()
    {
        List<Task<GameObject>> loadTasks = new();
        foreach (var item in GameManager.matColorList)
        {
            loadTasks.Add(Addressables.InstantiateAsync("Assets/Prefabs/BlockCell.prefab", Content.transform).Task);
        }
        GameObject[] results = await Task.WhenAll(loadTasks);
        for (int i = 0; i < results.Length; i++)
        {
            GameObject Cell = results[i];
            Cell.GetComponent<UIBlockCell>().Material = (BlockMaterial)i;
            Cell.transform.SetSiblingIndex(i);
        }
    }
}
