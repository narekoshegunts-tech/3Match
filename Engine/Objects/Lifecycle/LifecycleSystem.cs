using Engine.Objects.Components;
using Engine.Objects.Registries;

namespace Engine.Objects.Lifecycle;

internal sealed class LifecycleSystem
{
    public void Tick(
        GameObjectRegistry objects,
        BehaviourRegistry behaviours,
        BehaviourLifecycle lifecycle)
    {
        objects.ProcessAdditions();

        lifecycle.InitializePending();
        lifecycle.StartPending();
        behaviours.CommitActiveChanges();

        Update(behaviours.Active);
        LateUpdate(behaviours.Active);
    }

    private static void Update(IReadOnlyList<Behaviour> behaviours)
    {
        for (int i = 0; i < behaviours.Count; i++)
        {
            var behaviour = behaviours[i];

            if (behaviour.CanUpdate)
                behaviour.Update();
        }
    }

    private static void LateUpdate(IReadOnlyList<Behaviour> behaviours)
    {
        for (int i = 0; i < behaviours.Count; i++)
        {
            var behaviour = behaviours[i];

            if (behaviour.CanUpdate)
                behaviour.LateUpdate();
        }
    }

    public void ProcessDestruction(
        GameObjectRegistry objects)
    {
        while (objects.TryTakeRemoval(out var gameObject))
        {
            gameObject.NotifyDestroyedComponents();
        }
    }
}