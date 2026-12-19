using ContinentOfCY.Shared.Pathing;
using UnityEngine;

public static class GroundGoal
{
    private static readonly WalkGrid Grid = new WalkGrid();

    public static bool TryRead(Ray ray, out Vector3 point)
    {
        point = Vector3.zero;
        if (!TryHit(ray, out var hit))
        {
            return false;
        }

        return TryOpen(hit, out point);
    }

    private static bool TryHit(Ray ray, out Vector3 hit)
    {
        hit = Vector3.zero;
        if (Physics.Raycast(ray, out var ground) && IsMoveSurface(ground.collider.gameObject))
        {
            hit = ground.point;
            return true;
        }

        return TryPlane(ray, out hit);
    }

    private static bool IsMoveSurface(GameObject body)
    {
        return body.name == "Ground" || body.GetComponent<PlaceholderWall>() != null;
    }

    private static bool TryPlane(Ray ray, out Vector3 hit)
    {
        hit = Vector3.zero;
        var plane = new Plane(Vector3.up, Vector3.zero);
        if (!plane.Raycast(ray, out var distance))
        {
            return false;
        }

        hit = ray.GetPoint(distance);
        return true;
    }

    private static bool TryOpen(Vector3 hit, out Vector3 point)
    {
        point = Vector3.zero;
        if (!GridOpen.TryNearest(Grid, hit.x, hit.z, out var open))
        {
            return false;
        }

        point = new Vector3(open.X, 0f, open.Z);
        return true;
    }
}
