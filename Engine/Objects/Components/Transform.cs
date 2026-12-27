using System.Numerics;

namespace Engine.Objects.Components;

public sealed class Transform : Component
{
    private readonly List<Transform> _children = new();

    private Transform? _parent;

    public Vector2 LocalPosition { get; set; }

    public Vector2 LocalScale { get; set; } = Vector2.One;

    public float LocalRotation { get; set; }

    public Transform? Parent => _parent;

    public IReadOnlyList<Transform> Children { get; }

    internal Transform()
    {
        Children = _children.AsReadOnly();
    }

    public Matrix3x2 LocalMatrix =>
        Matrix3x2.CreateScale(LocalScale)
        * Matrix3x2.CreateRotation(LocalRotation)
        * Matrix3x2.CreateTranslation(LocalPosition);

    public Matrix3x2 WorldMatrix =>
        _parent is null
            ? LocalMatrix
            : LocalMatrix * _parent.WorldMatrix;

    public Vector2 Position
    {
        get => WorldMatrix.Translation;

        set
        {
            if (_parent is null)
            {
                LocalPosition = value;
                return;
            }

            if (!Matrix3x2.Invert(
                    _parent.WorldMatrix,
                    out var inverse))
            {
                throw new InvalidOperationException(
                    "Parent transform is not invertible.");
            }

            LocalPosition = Vector2.Transform(value, inverse);
        }
    }

    public void SetParent(Transform? parent)
    {
        if (GameObject.IsDestroyed || parent?.GameObject.IsDestroyed == true)
            throw new InvalidOperationException("Destroyed object");
        
        
        if (ReferenceEquals(_parent, parent))
            return;

        if (parent is not null
            && !GameObject.SharesScene(parent.GameObject))
        {
            throw new InvalidOperationException("Different scenes");
        }

        for (var current = parent;
             current is not null;
             current = current.Parent)
        {
            if (ReferenceEquals(current, this))
            {
                throw new InvalidOperationException(
                    "Transform hierarchy cannot contain cycles.");
            }
        }

        _parent?._children.Remove(this);

        _parent = parent;

        _parent?._children.Add(this);

        GameObject.NotifyHierarchyActivation();
    }

    public Vector2 TransformPoint(Vector2 point)
    {
        return Vector2.Transform(point, WorldMatrix);
    }

    internal void Detach()
    {
        _parent?._children.Remove(this);
        _parent = null;
    }
}