using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InventoryObjectUI : MonoBehaviour
{
    public Button button;
    public Image icon;
    public TextMeshProUGUI quantityText;
    private InventoryObject actualObject;

    public int index;

    public void Settle(InventoryObject inventoryObject)
    {

        actualObject = inventoryObject;
        icon.gameObject.SetActive(true);
        icon.sprite = inventoryObject.element.icon;
        quantityText.text = inventoryObject.quantity > 1 ? inventoryObject.quantity.ToString() : string.Empty;

    }
    
    public void Clear()
    {
        actualObject = null;
        icon.gameObject.SetActive(false);
        quantityText.text = string.Empty;
    }

    public void OnButtonClick()
    {
        InventoryController.instance.SelectedElement(index);
    }
}
