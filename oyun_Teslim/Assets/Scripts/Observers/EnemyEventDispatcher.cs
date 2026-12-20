using System.Collections.Generic;

public static class EnemyEventDispatcher
{
    private static readonly List<IEnemyObserver> _observers = new List<IEnemyObserver>();

    public static void RegisterObserver(IEnemyObserver observer)
    {
        if (observer != null && !_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public static void UnregisterObserver(IEnemyObserver observer)
    {
        if (observer != null)
        {
            _observers.Remove(observer);
        }
    }

    public static void NotifyEnemyDefeated(EnemyPrototype defeatedEnemy)
    {
        for (int i = _observers.Count - 1; i >= 0; i--)
        {
            _observers[i]?.OnEnemyDefeated(defeatedEnemy);
        }
    }
}