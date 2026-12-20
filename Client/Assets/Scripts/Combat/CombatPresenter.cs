using System.Collections.Generic;
using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using UnityEngine;

public sealed class CombatPresenter : MonoBehaviour
{
    public WorldView World;
    private readonly CombatAnimHook _anim = new CombatAnimHook();
    public string LastAnimationKey => _anim.LastKey;
    private readonly List<CombatProjectile> _pool = new List<CombatProjectile>();
    private readonly List<CombatBeam> _beams = new List<CombatBeam>();

    public void PlayShot(ProjectileEvent shot)
    {
        if (!TrySkill(shot.SkillId, out var skill) || World == null)
        {
            return;
        }

        PlayActor(shot.AttackerId, skill);
        if (skill.Delivery == SkillDelivery.Line)
        {
            Beam(shot, skill);
            return;
        }

        Fly(shot, skill);
    }

    public void PlayHit(CombatEvent combat)
    {
        if (!TrySkill(combat.SkillId, out var skill) || skill.Delivery != SkillDelivery.Melee)
        {
            return;
        }

        PlayActor(combat.AttackerId, skill);
        if (combat.Damage > 0)
        {
            FlashMelee(combat.TargetId, skill.VfxKey);
        }
    }

    private void PlayActor(int attackerId, SkillDef skill)
    {
        if (World != null && World.TryGetVisual(attackerId, out var visual))
        {
            _anim.Play(visual, skill.AnimationKey);
        }
    }

    private void Beam(ProjectileEvent shot, SkillDef skill)
    {
        if (!World.TryGetBody(shot.AttackerId, out var from) || !World.TryGetBody(shot.TargetId, out var target))
        {
            return;
        }

        RentBeam().Show(from.position, target.position, skill);
    }

    private CombatBeam RentBeam()
    {
        for (var i = 0; i < _beams.Count; i++)
        {
            if (!_beams[i].Showing)
            {
                return _beams[i];
            }
        }

        return CreateBeam();
    }

    private CombatBeam CreateBeam()
    {
        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "CombatBeam";
        Strip(body);
        PlaceholderLook.Apply(body, CombatVfxCatalog.ColorFor(CombatVfxCatalog.Beam));
        var beam = body.AddComponent<CombatBeam>();
        _beams.Add(beam);
        return beam;
    }

    private void Fly(ProjectileEvent shot, SkillDef skill)
    {
        if (!World.TryGetBody(shot.AttackerId, out var from) || !World.TryGetBody(shot.TargetId, out var target))
        {
            return;
        }

        var bolt = Rent(skill.VfxKey);
        bolt.Launch(from.position + Vector3.up * 0.6f, target, shot.TravelMs / 1000f);
    }

    private void FlashMelee(int targetId, string vfxKey)
    {
        if (!World.TryGetBody(targetId, out var target))
        {
            return;
        }

        var flash = Rent(vfxKey);
        flash.Launch(target.position + Vector3.up * 0.6f, target, 0.12f);
    }

    private CombatProjectile Rent(string vfxKey)
    {
        for (var i = 0; i < _pool.Count; i++)
        {
            if (!_pool[i].Flying)
            {
                Paint(_pool[i].gameObject, vfxKey);
                return _pool[i];
            }
        }

        return Create(vfxKey);
    }

    private CombatProjectile Create(string vfxKey)
    {
        var body = GameObject.CreatePrimitive(CombatVfxCatalog.ShapeFor(vfxKey));
        body.name = "CombatVfx";
        Strip(body);
        Paint(body, vfxKey);
        var shot = body.AddComponent<CombatProjectile>();
        _pool.Add(shot);
        return shot;
    }

    private static void Paint(GameObject body, string vfxKey)
    {
        body.transform.localScale = CombatVfxCatalog.ScaleFor(vfxKey);
        PlaceholderLook.Apply(body, CombatVfxCatalog.ColorFor(vfxKey));
    }

    private static void Strip(GameObject body)
    {
        var collider = body.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
    }

    private static bool TrySkill(int skillId, out SkillDef skill)
    {
        return SkillCatalog.TryGet(skillId, out skill);
    }
}
