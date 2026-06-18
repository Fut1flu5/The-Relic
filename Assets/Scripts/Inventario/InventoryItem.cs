using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(menuName = "The Relic/Inventory Item")]

public class InventoryItem : ScriptableObject
{
    public string itemName;
    public Sprite icon;
}
