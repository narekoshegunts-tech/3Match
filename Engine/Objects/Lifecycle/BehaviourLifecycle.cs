using Engine.Objects.Components;
using Engine.Objects.Registries;

namespace Engine.Objects.Lifecycle;

internal sealed class BehaviourLifecycle
{
    private readonly BehaviourRegistry _registry;
    private readonly ActivationDispatcher _activation;
    
    public BehaviourLifecycle(BehaviourRegistry registry)
    {
        _registry = registry;
        _activation = new ActivationDispatcher(ApplyActivation);
    }
    
    public void Observe(GameObject gameObject)
    {
        gameObject.Events.ComponentAdded += Register;

        gameObject.Events.ComponentDestroyed += Destroy;

        gameObject.Events.HierarchyActivationChanged +=
            NotifyObjectActivation;

        gameObject.Events.DestructionCompleted +=
            StopObserving;
    }
    
    private void StopObserving(GameObject gameObject)
    {
        gameObject.Events.ComponentAdded -= Register;

        gameObject.Events.ComponentDestroyed -= Destroy;

        gameObject.Events.HierarchyActivationChanged -=
            NotifyObjectActivation;

        gameObject.Events.DestructionCompleted -=
            StopObserving;
    }

    private void Register(Component component)
    {
        if (component is not Behaviour behaviour)
            return;

        behaviour.ActivationChanged += OnActivationChanged;

        if (behaviour.GameObject.IsActiveInHierarchy)
            _registry.QueueAwake(behaviour);
    }

    private void NotifyObjectActivation(GameObject gameObject)
    {
        QueueHierarchy(gameObject);

        _activation.Drain();
    }

    private void QueueHierarchy(GameObject gameObject)
    {
        var components = gameObject.Components;

        for (int i = 0; i < components.Count; i++)
        {
            if (components[i] is Behaviour behaviour)
                _activation.Enqueue(behaviour);
        }

        foreach (var child in gameObject.Transform.Children)
        {
            QueueHierarchy(child.GameObject);
        }
    }

    private void OnActivationChanged(Behaviour behaviour)
    {
        _activation.Enqueue(behaviour);
        _activation.Drain();
    }

    public void InitializePending()
    {
        int count = _registry.AwakeCount;

        for (int i = 0; i < count; i++)
        {
            if (_registry.TryTakeAwake(out var behaviour))
            {
                Initialize(behaviour);
            }
        }
    }

    private void Initialize(Behaviour behaviour)
    {
        if (behaviour.LifecycleState != BehaviourLifecycleState.Created
            || !behaviour.GameObject.IsActiveInHierarchy)
            return;

        behaviour.LifecycleState = BehaviourLifecycleState.Awakening;

        try
        {
            behaviour.Awake();
        }
        finally
        {
            behaviour.LifecycleState = BehaviourLifecycleState.Inactive;
        }
        
        OnActivationChanged(behaviour);
    }

    private void ApplyActivation(Behaviour behaviour)
    {
        if (behaviour.GameObject.IsDestroyed)
            return;

        switch (behaviour.LifecycleState)
        { 
            case BehaviourLifecycleState.Created:
                if (behaviour.GameObject.IsActiveInHierarchy)
                    _registry.QueueAwake(behaviour);
                return;

            case BehaviourLifecycleState.Awakening:
            case BehaviourLifecycleState.Destroyed:
                return;

            case BehaviourLifecycleState.Inactive:
                if (behaviour.IsActiveAndEnabled)
                    Enable(behaviour);
                return;

            case BehaviourLifecycleState.Active:
                if (!behaviour.IsActiveAndEnabled)
                    Disable(behaviour);
                return;
        }
    }

    public void StartPending()
    {
        int count = _registry.StartCount;
        
        for (int i = 0; i < count; i++)
        {
            if (_registry.TryTakeStart(out var behaviour))
                Start(behaviour);
        }
    }

    private void Start(Behaviour behaviour)
    { 
        if (behaviour.IsStarted
          || behaviour.LifecycleState != BehaviourLifecycleState.Active
          || !behaviour.IsActiveAndEnabled)
            return;

        behaviour.IsStarted = true;
        _registry.QueueActiveChange(behaviour);

        behaviour.Start();
    }

    public void Destroy(Component component)
    {
        if (component is not Behaviour behaviour)
            return;
        
        if (behaviour.LifecycleState == BehaviourLifecycleState.Destroyed)
            return;

        behaviour.ActivationChanged -= OnActivationChanged;

        if (behaviour.LifecycleState == BehaviourLifecycleState.Created)
        {
            behaviour.LifecycleState = BehaviourLifecycleState.Destroyed;
            _registry.Remove(behaviour);
            return;
        }

        try
        {
            Disable(behaviour);
        }
        finally
        {
            behaviour.LifecycleState = BehaviourLifecycleState.Destroyed;
            _registry.Remove(behaviour);

            behaviour.OnDestroy();
        }
    }
    
    private void Enable(Behaviour behaviour)
    {
        behaviour.LifecycleState = BehaviourLifecycleState.Active;
        
        _registry.QueueActiveChange(behaviour);
        behaviour.OnEnable();

        if (!behaviour.IsStarted && behaviour.IsActiveAndEnabled)
            _registry.QueueStart(behaviour);
    }

    private void Disable(Behaviour behaviour)
    {
        if (behaviour.LifecycleState != BehaviourLifecycleState.Active)
            return;

        behaviour.LifecycleState = BehaviourLifecycleState.Inactive;
        _registry.QueueActiveChange(behaviour);

        behaviour.OnDisable();
    }
}