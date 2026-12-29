using System;

namespace ContinentOfCY.Shared.Inventory
{
    public sealed class ItemCatalogException : Exception
    {
        public ItemCatalogException(string message)
            : base(message)
        {
        }
    }
}
