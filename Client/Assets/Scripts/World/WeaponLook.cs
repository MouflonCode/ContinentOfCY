using ContinentOfCY.Shared.Combat;
using UnityEngine;

public sealed class WeaponLook : MonoBehaviour
{
    private GameObject _weapon;

    public void Show(byte stance)
    {
        Clear();
        if (stance == WeaponStance.Melee)
        {
            _weapon = Make(PrimitiveType.Cube, new Vector3(0.12f, 0.12f, 0.9f), new Vector3(0.45f, 0.2f, 0.2f), new Color(0.75f, 0.75f, 0.8f));
            return;
        }

        if (stance == WeaponStance.Bow)
        {
            _weapon = Make(PrimitiveType.Cube, new Vector3(0.08f, 0.7f, 0.08f), new Vector3(0.4f, 0.15f, 0.15f), new Color(0.45f, 0.28f, 0.12f));
        }
    }

    private GameObject Make(PrimitiveType type, Vector3 scale, Vector3 local, Color color)
    {
        var weapon = GameObject.CreatePrimitive(type);
        weapon.name = "Weapon";
        weapon.transform.SetParent(transform, false);
        weapon.transform.localPosition = local;
        weapon.transform.localScale = scale;
        StripCollider(weapon);
        PlaceholderLook.Apply(weapon, color);
        return weapon;
    }

    private void Clear()
    {
        if (_weapon == null)
        {
            return;
        }

        Destroy(_weapon);
        _weapon = null;
    }

    private static void StripCollider(GameObject weapon)
    {
        var collider = weapon.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
    }
}
