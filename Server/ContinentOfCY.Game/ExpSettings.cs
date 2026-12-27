using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Progress;

namespace ContinentOfCY.Game;

public sealed class ExpSettings
{
    public ExpSettings(int rate)
    {
        Apply(rate);
    }

    public int Rate { get; private set; }

    public void Apply(int rate)
    {
        Rate = ExpRate.Clamp(rate);
    }

    public static ExpSettings FromEnv()
    {
        return new ExpSettings(Env.GetInt("EXP_RATE", ExpRate.Default));
    }
}
