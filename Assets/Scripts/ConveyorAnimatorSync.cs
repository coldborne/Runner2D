using UnityEngine;

// Подгоняет скорость анимации конвейера под скорость SurfaceEffector2D,
// чтобы рёбра ленты двигались вместе с коробками, а не быстрее или медленнее.
// Вешается на тот же объект, где Animator.
[RequireComponent(typeof(Animator))]
public class ConveyorAnimatorSync : MonoBehaviour
{
    [SerializeField] private SurfaceEffector2D _surfaceEffector;

    [Tooltip("На сколько юнитов сдвигается лента за один проход клипа. Для клипов ConveyorBelt это 0.25.")]
    [SerializeField] private float _cycleWorldLength = 0.25f;

    [Tooltip("Длительность клипа в секундах при скорости Animator = 1. Для клипов ConveyorBelt это 1.")]
    [SerializeField] private float _clipDuration = 1f;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();

        if (_surfaceEffector == null)
        {
            _surfaceEffector = GetComponent<SurfaceEffector2D>();
        }
    }

    private void Update()
    {
        if (_surfaceEffector == null)
        {
            return;
        }

        // Масштаб объекта растягивает ленту, а значит и расстояние между рёбрами.
        float cycleLength = _cycleWorldLength * Mathf.Abs(transform.lossyScale.x);
        float beltSpeed = Mathf.Abs(_surfaceEffector.speed);

        // Направление задаётся выбором клипа (Right или Left), здесь только темп.
        _animator.speed = beltSpeed / cycleLength * _clipDuration;
    }
}
