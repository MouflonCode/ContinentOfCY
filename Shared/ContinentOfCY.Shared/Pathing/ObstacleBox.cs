namespace ContinentOfCY.Shared.Pathing
{
    public readonly struct ObstacleBox
    {
        public ObstacleBox(float minX, float maxX, float minZ, float maxZ, float height)
        {
            MinX = minX;
            MaxX = maxX;
            MinZ = minZ;
            MaxZ = maxZ;
            Height = height;
        }

        public float MinX { get; }
        public float MaxX { get; }
        public float MinZ { get; }
        public float MaxZ { get; }
        public float Height { get; }
        public float CenterX => (MinX + MaxX) * 0.5f;
        public float CenterZ => (MinZ + MaxZ) * 0.5f;
        public float SizeX => MaxX - MinX;
        public float SizeZ => MaxZ - MinZ;

        public bool OverlapsCell(float centerX, float centerZ, float half)
        {
            return centerX + half >= MinX
                && centerX - half <= MaxX
                && centerZ + half >= MinZ
                && centerZ - half <= MaxZ;
        }
    }
}
