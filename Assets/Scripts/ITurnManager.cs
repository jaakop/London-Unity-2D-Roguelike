using System;

public interface ITurnManager
{
    event Action OnTick;

    void Tick();
}
