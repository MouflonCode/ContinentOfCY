using UnityEngine;

public static class RuntimeDestroy
{
    public static void Kill(Object target)
    {
        if (target == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Object.Destroy(target);
            return;
        }

        Object.DestroyImmediate(target);
    }

    public static void Retire(GameObject target)
    {
        if (target == null)
        {
            return;
        }

        target.name = target.name + "Retired";
        target.SetActive(false);
        Kill(target);
    }
}
