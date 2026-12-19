using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class PlayerMoveBook
{
    private readonly Dictionary<int, PlayerMove> _moves = new();
    private readonly object _gate = new();

    public void Add(WorldEntity entity)
    {
        lock (_gate)
        {
            _moves[entity.Id] = new PlayerMove();
        }
    }

    public void Remove(WorldEntity entity)
    {
        lock (_gate)
        {
            _moves.Remove(entity.Id);
        }
    }

    public void Aim(WorldEntity entity, MoveIntent intent)
    {
        lock (_gate)
        {
            if (!_moves.TryGetValue(entity.Id, out var move))
            {
                return;
            }

            move.GoalX = MapBounds.Clamp(intent.X);
            move.GoalZ = MapBounds.Clamp(intent.Z);
            move.Dirty = true;
            move.Active = true;
        }
    }

    public void Halt(WorldEntity entity)
    {
        lock (_gate)
        {
            if (!_moves.TryGetValue(entity.Id, out var move))
            {
                return;
            }

            HaltMove(entity, move);
        }
    }

    public bool TryGet(WorldEntity entity, out PlayerMove move)
    {
        lock (_gate)
        {
            return _moves.TryGetValue(entity.Id, out move!);
        }
    }

    private static void HaltMove(WorldEntity entity, PlayerMove move)
    {
        move.Active = false;
        move.Dirty = false;
        move.Cursor.ClearPath();
        entity.DestX = entity.X;
        entity.DestZ = entity.Z;
    }
}
