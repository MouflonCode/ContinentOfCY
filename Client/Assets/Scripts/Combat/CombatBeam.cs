using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Pathing;
using UnityEngine;

public sealed class CombatBeam : MonoBehaviour
{
    private static readonly WalkGrid Grid = new WalkGrid();
    private float _until;

    public bool Showing => Time.time < _until;

    public void Show(Vector3 from, Vector3 toward, SkillDef skill)
    {
        LineCast.Segment(Grid, Point(from), Point(toward), skill.Range, out var start, out var end);
        Place(start, end, skill.Width);
        _until = Time.time + 0.18f;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (!Showing)
        {
            gameObject.SetActive(false);
        }
    }

    private void Place(Waypoint start, Waypoint end, float width)
    {
        var from = new Vector3(start.X, 0.7f, start.Z);
        var to = new Vector3(end.X, 0.7f, end.Z);
        var delta = to - from;
        var length = Mathf.Max(0.2f, delta.magnitude);
        transform.position = from + (delta * 0.5f);
        transform.rotation = delta.sqrMagnitude < 0.0001f ? Quaternion.identity : Quaternion.LookRotation(delta.normalized, Vector3.up);
        var thick = Mathf.Max(0.12f, width);
        transform.localScale = new Vector3(thick, thick, length);
    }

    private static Waypoint Point(Vector3 point)
    {
        return new Waypoint(point.x, point.z);
    }
}
