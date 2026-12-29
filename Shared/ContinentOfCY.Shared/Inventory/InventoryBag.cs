using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    public sealed class InventoryBag
    {
        private readonly List<BagItem> _items = new List<BagItem>();
        private readonly BagCells _cells = new BagCells();
        private int _nextId = 1;

        public int Count => _items.Count;

        public BagItem this[int index] => _items[index];

        public int Occupant(int x, int y)
        {
            return _cells.At(x, y);
        }

        public bool TryGet(int instanceId, out BagItem item)
        {
            for (var i = 0; i < _items.Count; i++)
            {
                if (_items[i].InstanceId != instanceId)
                {
                    continue;
                }

                item = _items[i];
                return true;
            }

            item = null!;
            return false;
        }

        public bool TryGetAt(int x, int y, out BagItem item)
        {
            return TryGet(_cells.At(x, y), out item);
        }

        public int Add(string key, int count)
        {
            return BagAdd.Run(this, key, count);
        }

        public bool TryPlace(string key, int count, int x, int y)
        {
            return ItemCatalog.TryGet(key, out var def) && BagPlace.Run(this, def, count, x, y);
        }

        public bool TryPlace(BagItem item)
        {
            return item != null && ItemCatalog.TryGet(item.Key, out var def) && BagPlace.Run(this, def, item);
        }

        public bool TryMove(int instanceId, int x, int y)
        {
            return BagMove.Run(this, instanceId, x, y);
        }

        public bool CanMove(int instanceId, int x, int y)
        {
            return BagMove.Can(this, instanceId, x, y);
        }

        public bool TryTake(int instanceId, out BagItem item)
        {
            return BagHold.TryTake(this, instanceId, out item);
        }

        public bool TryReturn(BagItem item)
        {
            return BagHold.TryReturn(this, item);
        }

        public bool TryReturnAt(BagItem item, int x, int y)
        {
            return BagHold.TryReturnAt(this, item, x, y);
        }

        public bool CanReturnAt(BagItem item, int x, int y)
        {
            return BagHold.CanReturnAt(this, item, x, y);
        }

        internal List<BagItem> Items => _items;
        internal BagCells Cells => _cells;

        internal int NextId()
        {
            return _nextId++;
        }

        internal void Insert(BagItem item, ItemDef def)
        {
            _items.Add(item);
            _cells.Stamp(item, def);
        }

        internal void Remove(BagItem item, ItemDef def)
        {
            _cells.Clear(item, def);
            _items.Remove(item);
        }

        internal void Relocate(BagItem item, ItemDef def, BagSpot spot)
        {
            _cells.Clear(item, def);
            item.X = spot.X;
            item.Y = spot.Y;
            _cells.Stamp(item, def);
        }
    }
}
