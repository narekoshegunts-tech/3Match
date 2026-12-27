using Engine.Objects.Lifecycle;

namespace Engine.Objects.Components;

public abstract class Behaviour: Component
{
    private bool _enabled = true;

    public bool Enabled
    {
        get => _enabled;
        set
        {
            if (_enabled == value)
                return;
            _enabled = value;
            ActivationChanged?.Invoke(this);
        }
    }

    public bool IsActiveAndEnabled =>
        IsAttached
        && Enabled
        && GameObject.IsActiveInHierarchy;
    
    internal event Action<Behaviour>? ActivationChanged;
    
    internal BehaviourLifecycleState LifecycleState { get; set; } = BehaviourLifecycleState.Created;
    
    internal bool IsStarted{ get; set; }
    
    internal bool CanUpdate =>
        IsStarted && IsActiveAndEnabled && LifecycleState == BehaviourLifecycleState.Active;

    public virtual void Awake() {}
    public virtual void OnEnable() {}
    public virtual void Start() {}
    public virtual void Update() {}
    public virtual void LateUpdate() {}
    public virtual void OnDisable() {}
    public virtual void OnDestroy() {}
}