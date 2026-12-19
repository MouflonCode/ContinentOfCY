using ContinentOfCY.Shared.Equipment;
using UnityEngine;

public sealed class CharacterSocketRig : MonoBehaviour
{
    private readonly Transform[] _sockets = new Transform[EquipmentSlot.Count];
    private readonly GameObject[] _attached = new GameObject[EquipmentSlot.Count];
    private ItemVisualCatalogSO _catalog;
    private ICharacterAppearanceRenderer _appearance;

    public void Bind(ItemVisualCatalogSO catalog, ICharacterAppearanceRenderer appearance)
    {
        _catalog = catalog != null ? catalog : ItemVisualCatalogSO.LoadOrCreate();
        _appearance = appearance;
        EnsureSockets();
    }

    public Transform Socket(byte slot)
    {
        EnsureSockets();
        return EquipmentSlot.IsKnown(slot) ? _sockets[slot] : transform;
    }

    public void Apply(EquipmentLoadout loadout)
    {
        EnsureSockets();
        var catalog = Catalog();
        var mask = VisualMaskFlags.None;
        var blockOffHand = catalog.IsTwoHanded(loadout.Get(EquipmentSlot.MainHand));
        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            mask |= ApplySlot(slot, loadout, catalog, blockOffHand);
        }

        loadout.SetMask(mask);
        NotifyAppearance(mask);
    }

    public void Clear()
    {
        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            Detach(slot);
        }

        NotifyAppearance(VisualMaskFlags.None);
    }

    private VisualMaskFlags ApplySlot(byte slot, EquipmentLoadout loadout, ItemVisualCatalogSO catalog, bool blockOffHand)
    {
        Detach(slot);
        if (slot == EquipmentSlot.OffHand && blockOffHand)
        {
            return VisualMaskFlags.None;
        }

        var itemId = loadout.Get(slot);
        if (itemId == VisualItemId.None || !catalog.TryGet(itemId, out var entry))
        {
            return VisualMaskFlags.None;
        }

        _attached[slot] = ItemVisualFactory.Create(entry, _sockets[slot]);
        return entry.Mask;
    }

    private void Detach(byte slot)
    {
        if (_attached[slot] == null)
        {
            return;
        }

        RuntimeDestroy.Kill(_attached[slot]);
        _attached[slot] = null;
    }

    private void NotifyAppearance(VisualMaskFlags mask)
    {
        if (_appearance != null)
        {
            _appearance.SetVisibilityMask(mask);
        }
    }

    private void EnsureSockets()
    {
        if (_sockets[0] != null)
        {
            return;
        }

        _sockets[EquipmentSlot.Head] = CreateSocket("HeadSocket");
        _sockets[EquipmentSlot.Armor] = CreateSocket("ArmorSocket");
        _sockets[EquipmentSlot.Gloves] = CreateSocket("GlovesSocket");
        _sockets[EquipmentSlot.Boots] = CreateSocket("BootsSocket");
        _sockets[EquipmentSlot.MainHand] = CreateSocket("MainHandSocket");
        _sockets[EquipmentSlot.OffHand] = CreateSocket("OffHandSocket");
    }

    private Transform CreateSocket(string name)
    {
        var socket = new GameObject(name).transform;
        socket.SetParent(transform, false);
        socket.localPosition = Vector3.zero;
        return socket;
    }

    private ItemVisualCatalogSO Catalog()
    {
        if (_catalog == null)
        {
            _catalog = ItemVisualCatalogSO.LoadOrCreate();
        }

        return _catalog;
    }
}
