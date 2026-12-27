using ContinentOfCY.Shared.Messages;

public sealed class LocalLifeView
{
    private readonly WorldView _world;
    private readonly HudView _hud;
    private readonly ClickInput _input;
    private readonly MoveStick _stick;
    private readonly FollowCamera _camera;

    public LocalLifeView(WorldView world, HudView hud, ClickInput input, MoveStick stick, FollowCamera camera)
    {
        _world = world;
        _hud = hud;
        _input = input;
        _stick = stick;
        _camera = camera;
    }

    public void EnterWorld()
    {
        SetWorldInput(true);
        _camera.SnapToTarget();
    }

    public void ApplySpawn(EntitySpawn spawn)
    {
        ShowSpawnHp(spawn);
        RestoreIfLocalAlive(spawn);
    }

    public void ApplyCombat(CombatEvent combat)
    {
        ShowLocalHp(combat);
        HoldIfLocalDead(combat);
    }

    public void ApplyExperience(ExperienceEvent gain)
    {
        if (!gain.Leveled)
        {
            return;
        }

        _hud.SetHp(gain.Hp, gain.MaxHp);
        _hud.SetMana(_hud.MaxMana, _hud.MaxMana);
    }

    private void ShowSpawnHp(EntitySpawn spawn)
    {
        if (!IsLocal(spawn.EntityId))
        {
            return;
        }

        _hud.SetHp(spawn.Hp, spawn.MaxHp);
        _hud.SetMana(_hud.MaxMana, _hud.MaxMana);
    }

    private void ShowLocalHp(CombatEvent combat)
    {
        if (!IsLocal(combat.TargetId))
        {
            return;
        }

        _hud.SetHp(combat.TargetHp, _hud.MaxHp);
    }

    private void HoldIfLocalDead(CombatEvent combat)
    {
        if (!IsLocal(combat.TargetId) || combat.TargetHp > 0)
        {
            return;
        }

        SetWorldInput(false);
        _input.ClearLock();
        _world.PredictLocalStop();
    }

    private void RestoreIfLocalAlive(EntitySpawn spawn)
    {
        if (!IsLocal(spawn.EntityId) || spawn.Hp <= 0)
        {
            return;
        }

        EnterWorld();
    }

    private bool IsLocal(int entityId)
    {
        return entityId == _world.LocalPlayerId;
    }

    private void SetWorldInput(bool enabled)
    {
        _input.EnabledInput = enabled;
        _stick.EnabledInput = enabled;
    }
}
