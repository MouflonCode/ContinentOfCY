using UnityEngine;

public static class EntityLookRestore
{
    public static void Restore(Transform entityRoot)
    {
        var binder = entityRoot.GetComponentInChildren<CharacterVisualBinder>();
        if (binder != null)
        {
            binder.RestoreLook();
            return;
        }

        MonsterVisualFactory.RestoreLook(entityRoot);
    }

    public static void Tint(Transform entityRoot, Color color)
    {
        var visual = WorldEntityFactory.Visual(entityRoot.gameObject);
        var renderers = visual.GetComponentsInChildren<Renderer>();
        for (var i = 0; i < renderers.Length; i++)
        {
            AppearanceTint.Apply(renderers[i], color);
        }
    }
}
