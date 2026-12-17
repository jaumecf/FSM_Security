using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    [Header("Configuració de la Porta")]
    [SerializeField] private float _moveDistance = 3.8f;
    [SerializeField] private float _speed = 4f;

    private Vector3 _closedPos;
    private Vector3 _openPos;
    private bool _isOpen = false;

    private void Start()
    {
        _closedPos = transform.position;
        _openPos = _closedPos + Vector3.up * _moveDistance;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            _isOpen = !_isOpen;

        Vector3 target = _isOpen ? _openPos : _closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);
    }
}