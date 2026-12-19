using UnityEngine;

public static class MonsterVisualFactory
{
    public static readonly Color AliveColor = new Color(0.6f, 0.15f, 0.15f);

    public static Transform Attach(Transform entityRoot)
    {
        var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "MonsterVisual";
        visual.transform.SetParent(entityRoot, false);
        visual.transform.localPosition = Vector3.zero;
        StripCollider(visual);
        AppearanceTint.ApplyLit(visual, AliveColor);
        visual.AddComponent<CombatPulse>();
        visual.AddComponent<PlaceholderCharacterAnimPlayer>().Bind(CharacterAnimCatalogSO.LoadOrCreate());
        return visual.transform;
    }

    public static void RestoreLook(Transform entityRoot)
    {
        var visual = entityRoot.Find("MonsterVisual");
        if (visual == null)
        {
            return;
        }

        AppearanceTint.Apply(visual.GetComponent<Renderer>(), AliveColor);
    }

    private static void StripCollider(GameObject visual)
    {
        var collider = visual.GetComponent<Collider>();
        if (collider != null)
        {
            RuntimeDestroy.Kill(collider);
        }
    }
}
