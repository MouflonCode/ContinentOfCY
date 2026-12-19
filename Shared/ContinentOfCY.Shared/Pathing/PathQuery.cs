namespace ContinentOfCY.Shared.Pathing
{
    public readonly struct PathQuery
    {
        public PathQuery(Waypoint start, Waypoint goal)
        {
            Start = start;
            Goal = goal;
        }

        public Waypoint Start { get; }
        public Waypoint Goal { get; }
    }
}
