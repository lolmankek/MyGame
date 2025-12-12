using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 4f;
    private Rigidbody2D _rb;
    private Animator _animator;
    private Vector2 _movement;
    private string _isRunning = "isRunning";
    private Vector3 _mousePositon;

    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _movement.Set(InputManager.Movement.x, InputManager.Movement.y);
        _rb.linearVelocity = _movement *_moveSpeed;
        
        _mousePositon = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        
        IsRunning();
        FlipX();
    }


    private void IsRunning()
    {
        _animator.SetBool(_isRunning,_movement!=Vector2.zero);
    }
    private void FlipX()
    {
        if (_mousePositon.x > transform.position.x)
        {
            transform.localScale = new Vector3(1,1,1);
        }
        else
        {
            transform.localScale = new Vector3(-1,1,1);
        }
    }
}
