public struct GuiOrigin
{
    public int X;
    public int Y;

    public GuiOrigin(int x, int y)
    {
        X = x;
        Y = y;
    }

    public GuiOrigin Down(int delta)
    {
        return new GuiOrigin(X, Y + delta);
    }
}
