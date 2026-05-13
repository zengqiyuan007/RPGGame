using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]

public class ItemDetials
{
    public string itemName;

    public int itemID;

    public ItemType itemType;

    public Sprite ItemIcon;

    public Sprite ItemOnWorldIcon;

    public string itemDescription;

    public bool canPickUp;

    public bool canDropped;

    public bool canCarried;

    public int itemPrice;

    [Range(0,1)]
    public float sellPercentage;
}