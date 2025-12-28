using System.Collections.Generic;
using UnityEngine;

public class ItemDictionary : MonoBehaviour
{
    public List<Item> itemPrefabs = new List<Item>();

    void Awake()
    {
        // Autoasignar IDs únicos (1,2,3...)
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            if (itemPrefabs[i] != null)
                itemPrefabs[i].ID = i + 1;
        }

        SaveSystemSQLite.PopulateItemCatalogFromDictionary(this);
    }
}