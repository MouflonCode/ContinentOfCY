using System;
using System.Collections.Generic;

namespace ContinentOfCY.Shared.Pathing
{
    internal sealed class PathSearch
    {
        private readonly WalkGrid _grid;
        private readonly float[] _g;
        private readonly int[] _came;
        private readonly byte[] _state;
        private readonly List<int> _open = new List<int>();
        private GridCoord _start;

        public PathSearch(WalkGrid grid)
        {
            _grid = grid;
            _g = new float[grid.CellTotal];
            _came = new int[grid.CellTotal];
            _state = new byte[grid.CellTotal];
        }

        public bool TryFind(GridCoord start, GridCoord goal, int nodeBudget, List<GridCoord> cells)
        {
            Reset();
            if (!CanSearch(start, goal))
            {
                return false;
            }

            _start = start;
            Open(start, 0, -1);
            return Expand(goal, nodeBudget, cells);
        }

        private bool Expand(GridCoord goal, int nodeBudget, List<GridCoord> cells)
        {
            var expanded = 0;
            while (_open.Count > 0 && expanded < nodeBudget)
            {
                var current = PopBest(goal);
                expanded++;
                if (Reached(current, goal, cells))
                {
                    return true;
                }

                VisitNeighbors(current);
            }

            return false;
        }

        private bool Reached(int current, GridCoord goal, List<GridCoord> cells)
        {
            if (current != _grid.Index(goal))
            {
                _state[current] = 2;
                return false;
            }

            Reconstruct(current, cells);
            return true;
        }

        private void VisitNeighbors(int current)
        {
            var origin = _grid.FromIndex(current);
            for (var i = 0; i < GridNeighbors.Count; i++)
            {
                TryNeighbor(current, origin, i);
            }
        }

        private void TryNeighbor(int current, GridCoord origin, int step)
        {
            var next = GridNeighbors.At(origin, step);
            if (!_grid.Walkable(next))
            {
                return;
            }

            var index = _grid.Index(next);
            if (_state[index] == 2)
            {
                return;
            }

            var score = _g[current] + GridNeighbors.Cost(step);
            if (_state[index] == 1 && score >= _g[index])
            {
                return;
            }

            Open(next, score, current);
        }

        private int PopBest(GridCoord goal)
        {
            var bestSlot = 0;
            var bestScore = float.MaxValue;
            for (var i = 0; i < _open.Count; i++)
            {
                var score = Rank(_open[i], goal);
                if (score >= bestScore)
                {
                    continue;
                }

                bestScore = score;
                bestSlot = i;
            }

            var chosen = _open[bestSlot];
            _open.RemoveAt(bestSlot);
            return chosen;
        }

        private float Rank(int index, GridCoord goal)
        {
            var cell = _grid.FromIndex(index);
            var dx1 = cell.X - goal.X;
            var dz1 = cell.Z - goal.Z;
            var dx2 = _start.X - goal.X;
            var dz2 = _start.Z - goal.Z;
            var cross = Math.Abs((dx1 * dz2) - (dz1 * dx2)) * 0.001f;
            return _g[index] + Heuristic(cell, goal) + cross;
        }

        private static float Heuristic(GridCoord from, GridCoord goal)
        {
            var dx = Math.Abs(from.X - goal.X);
            var dz = Math.Abs(from.Z - goal.Z);
            var diag = Math.Min(dx, dz);
            return diag * 1.4142135f + (Math.Max(dx, dz) - diag);
        }

        private void Open(GridCoord cell, float score, int cameFrom)
        {
            var index = _grid.Index(cell);
            _g[index] = score;
            _came[index] = cameFrom;
            if (_state[index] != 1)
            {
                _open.Add(index);
            }

            _state[index] = 1;
        }

        private void Reconstruct(int goal, List<GridCoord> cells)
        {
            cells.Clear();
            var current = goal;
            while (current >= 0)
            {
                cells.Add(_grid.FromIndex(current));
                current = _came[current];
            }

            cells.Reverse();
        }

        private bool CanSearch(GridCoord start, GridCoord goal)
        {
            return _grid.Walkable(start) && _grid.Walkable(goal);
        }

        private void Reset()
        {
            Array.Clear(_state, 0, _state.Length);
            _open.Clear();
        }
    }
}
