using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;


public class Player : Alien
{
    private Controls _input;
    private Vector2 _movePosition;
    private Rigidbody2D _rigidbody2D;
    private Camera _camera;
    private CircleCollider2D _collider2D;
    private float radius;
    [SerializeField] private AudioSource ClickSound;
    [SerializeField] private LayerMask victimMask;


    private void Start()
    {
        _camera = Camera.main;
    }

    private void Awake()
    {
        _collider2D = GetComponentInChildren<CircleCollider2D>();
        _input = new Controls();
        _rigidbody2D = GetComponentInChildren<Rigidbody2D>();
        radius = _collider2D.radius;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _movePosition = context.ReadValue<Vector2>();
        var position = ScreenToWorldPosition(_movePosition);
        _rigidbody2D.position = position;
    }

    private void Abduct(InputAction.CallbackContext context)
    {
        if (ClickSound)
        {
            ClickSound.Play();
        }
        
        var victimsToAbduct = Physics2D.OverlapCircleAll(_collider2D.bounds.center, radius, victimMask);
        foreach (var victimCollider in victimsToAbduct)
        {
            var victim = victimCollider.gameObject.GetComponentInParent<Victim>();
            if (!victim) continue;
            Abduct(victim);
        }
    }

    private void OnEnable()
    {
        _input.Enable();
        _input.Player.Abduct.performed += Abduct;
    }

    private void OnDisable()
    {
        _input.Disable();
        _input.Player.Abduct.performed -= Abduct;
    }

    public void IncreaseRadius(float radiusMultiplier, float radiusLimit, float scaleLimit)
    {
        if (gameObject.transform.localScale.x <= scaleLimit)
        {
            gameObject.transform.localScale *= radiusMultiplier;
        }
        
        if (radius <= radiusLimit)
        {
            radius *= radiusMultiplier;
        }
    }

    private Vector2 ScreenToWorldPosition(Vector2 position)
    {
        var point = _camera.ScreenToWorldPoint(new Vector3(position.x, position.y, _camera.nearClipPlane));
        return point;
    }
}