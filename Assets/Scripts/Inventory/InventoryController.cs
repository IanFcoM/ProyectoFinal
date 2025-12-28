using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance;

    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;

    public GameObject[] itemPrefabs; // lo puedes dejar o no usarlo ya
    private ItemDictionary itemDictionary;

    public bool IsOpen => inventoryPanel != null && inventoryPanel.activeSelf;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        itemDictionary = FindFirstObjectByType<ItemDictionary>();

        // Cargar inventario desde SQLite
        var savedInv = SaveSystemSQLite.LoadInventory();

        if (savedInv != null && savedInv.Count > 0)
        {
            SetInventoryItems(savedInv);
        }
        else
        {
            // Nueva partida o sin datos - crear slots vacíos
            CreateEmptySlots();
        }
    }

    public bool AddItem(GameObject itemPrefab)
    {
        //Busca el slot vacío
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                return true;
            }
        }

        Debug.Log("El inventario está lleno");
        return false;
    }

    private void CreateEmptySlots()
    {
        // Limpiar por si acaso
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        var invData = new List<InventorySaveData>();

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot == null) continue;

            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item == null) continue;

                int slotIndex = slotTransform.GetSiblingIndex();
                invData.Add(new InventorySaveData
                {
                    itemID = item.ID,
                    slotIndex = slotIndex
                });
            }
        }

        return invData;
    }

    public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    {
        // 1) Limpiar panel
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // 2) Crear nuevos slots
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }

        // 3) Rellenar slots con los ítems guardados
        if (inventorySaveData == null) return;

        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < 0 || data.slotIndex >= slotCount)
                continue;

            Transform slotTransform = inventoryPanel.transform.GetChild(data.slotIndex);
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot == null) continue;

            GameObject itemPrefab = itemDictionary != null
                ? itemDictionary.GetItemPrefab(data.itemID)
                : null;

            if (itemPrefab != null)
            {
                GameObject item = Instantiate(itemPrefab, slot.transform);
                RectTransform rt = item.GetComponent<RectTransform>();
                if (rt != null) rt.anchoredPosition = Vector2.zero;

                slot.currentItem = item;
            }
        }
    }

    public void OpenInventory()
    {
        if (inventoryPanel == null) return;
        inventoryPanel.SetActive(true);
    }

    public void CloseInventory()
    {
        if (inventoryPanel == null) return;
        inventoryPanel.SetActive(false);
    }

    public void ToggleInventory()
    {
        if (inventoryPanel == null) return;
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }
}