using System;

namespace ArrowPuzzle
{
    public interface IHomeView
    {
        event Action PlayRequested;
        void Render(int level, int levelCount, bool complete);
    }

    public interface IInGameView
    {
        event Action RestartRequested;
        void Render(int level, int lives);
    }

    public interface IGameStatusView
    {
        event Action HomeRequested;
        event Action RestartRequested;
        event Action NextRequested;
        void Render(string title, string detail, bool restart, bool next);
    }
}
