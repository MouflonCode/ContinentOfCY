using System;
using ContinentOfCY.Shared.Equipment;
using UnityEngine;

[Serializable]
public sealed class ItemVisualEntry
{
    public string ItemKey = string.Empty;
    public byte Slot = EquipmentSlot.MainHand;
    public VisualMaskFlags Mask = VisualMaskFlags.None;
    public bool TwoHanded;
    public PrimitiveType Shape = PrimitiveType.Cube;
    public Vector3 Scale = Vector3.one;
    public Vector3 LocalPosition;
    public Color Color = Color.white;
    public GameObject Prefab;
}
