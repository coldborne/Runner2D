using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Grabber : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private InputReader _inputReader;

    [Tooltip("Слои, предметы на которых можно брать. Ленту в этот список не включайте.")]
    [SerializeField] private LayerMask _draggableLayers = ~0;

    [Header("Как предмет тянется за курсором")]
    [Tooltip("Максимальная сила, умножается на массу предмета.")]
    [SerializeField] private float _maximumForce = 1000f;

    [Tooltip("Жёсткость пружины: больше - предмет точнее следует за курсором.")]
    [SerializeField] private float _frequency = 10f;

    [Tooltip("1 - без раскачивания, меньше 1 - предмет пружинит.")]
    [Range(0f, 1f)]
    [SerializeField] private float _dampingRatio = 1f;

    [Header("Отпускание")]
    [Tooltip("Ограничение скорости при отпускании, чтобы предмет нельзя было швырнуть через весь экран.")]
    [SerializeField] private float _maximumReleaseSpeed = 5f;

    private Rigidbody2D _draggedBody;
    private TargetJoint2D _joint;

    public bool IsDragging => _joint != null;

    private void OnEnable()
    {
        _inputReader.LeftMouseButtonPressed += TryGrab;
        _inputReader.LeftMouseButtonReleased += Release;
    }

    private void OnDisable()
    {
        Release();

        _inputReader.LeftMouseButtonPressed -= TryGrab;
        _inputReader.LeftMouseButtonReleased -= Release;
    }

    private void TryGrab(Vector2 pointerWorldPosition)
    {
        Collider2D hitCollider = Physics2D.OverlapPoint(pointerWorldPosition, _draggableLayers);

        if (hitCollider == null)
        {
            return;
        }

        Rigidbody2D hitBody = hitCollider.attachedRigidbody;

        if (hitBody == null || hitBody.bodyType != RigidbodyType2D.Dynamic)
        {
            return;
        }

        _draggedBody = hitBody;
        _draggedBody.WakeUp();

        _joint = _draggedBody.gameObject.AddComponent<TargetJoint2D>();
        _joint.autoConfigureTarget = false;

        _joint.anchor = _draggedBody.transform.InverseTransformPoint(pointerWorldPosition);
        _joint.target = pointerWorldPosition;
        _joint.maxForce = _maximumForce * _draggedBody.mass;
        _joint.frequency = _frequency;
        _joint.dampingRatio = _dampingRatio;
    }

    private void Update()
    {
        if (IsDragging)
        {
            Vector2 pointerWorldPosition = _inputReader.GetPointerWorldPosition(Mouse.current);
            _joint.target = pointerWorldPosition;
        }
    }

    private void Release()
    {
        if (!IsDragging)
        {
            return;
        }

        Destroy(_joint);

        if (_draggedBody != null)
        {
            _draggedBody.linearVelocity = Vector2.ClampMagnitude(_draggedBody.linearVelocity, _maximumReleaseSpeed);
        }

        ClearDragState();
    }

    private void ClearDragState()
    {
        _joint = null;
        _draggedBody = null;
    }
}
