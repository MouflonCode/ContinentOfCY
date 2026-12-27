using System.Security.Cryptography;

namespace ContinentOfCY.Game;

public readonly struct FileStamp
{
    public FileStamp(string path, long writeTicks, long length, long contentHash, bool exists)
    {
        Path = path;
        WriteTicks = writeTicks;
        Length = length;
        ContentHash = contentHash;
        Exists = exists;
    }

    public string Path { get; }
    public long WriteTicks { get; }
    public long Length { get; }
    public long ContentHash { get; }
    public bool Exists { get; }

    public static FileStamp Read(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return new FileStamp(path, 0, 0, 0, false);
        }

        return ReadExisting(path);
    }

    public bool Matches(FileStamp other)
    {
        return Path == other.Path
            && WriteTicks == other.WriteTicks
            && Length == other.Length
            && ContentHash == other.ContentHash
            && Exists == other.Exists;
    }

    private static FileStamp ReadExisting(string path)
    {
        var info = new FileInfo(path);
        return new FileStamp(path, info.LastWriteTimeUtc.Ticks, info.Length, Hash(path), true);
    }

    private static long Hash(string path)
    {
        var bytes = SHA256.HashData(File.ReadAllBytes(path));
        return BitConverter.ToInt64(bytes, 0);
    }
}
