namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemHandsNames
    {
        public static byte Parse(string name)
        {
            if (name == "none")
            {
                return ItemHands.None;
            }

            if (name == "one")
            {
                return ItemHands.One;
            }

            if (name == "two")
            {
                return ItemHands.Two;
            }

            throw JsonText.Fail("Unknown item hands " + name + ".");
        }
    }
}
