using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Walker : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private GameObject world;
    
    [SerializeField, Tooltip("Задержка до ходьбы")]
    private float walkDelay;
    
    [SerializeField, Tooltip("Время ходьбы")]
    private float walkingTime;
    
    private Rigidbody2D _rigidbody2D;
    private Vector2 _worldBoundaries;
    [SerializeField]private Animator movingAnimation;
    
    private Coroutine _walkWaitingCoroutine;

    private Coroutine _walkCoroutine;
    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        world = GameObject.FindWithTag("World");
        _worldBoundaries = world.GetComponentInChildren<Collider2D>().bounds.extents;
    }
    
    private void OnEnable()
    {
        _walkWaitingCoroutine = StartCoroutine(WalkWaiting());
    }

    private void OnDisable()
    {
        CancelWalking();
    }

    private IEnumerator WalkWaiting()
    {
        yield return new WaitForSeconds(walkDelay);
        if (movingAnimation){
            _walkCoroutine = StartCoroutine(Walking());
        }
        _walkWaitingCoroutine = null;
    }
    
    private IEnumerator Walking()
    {
        movingAnimation.SetBool("Walking", true);
        MoveRandomly();
        yield return new WaitForSeconds(walkingTime);
        movingAnimation.SetBool("Walking", false);
        StopMoving();
        _walkCoroutine = null;
        _walkWaitingCoroutine =  StartCoroutine(WalkWaiting());
    }

    private void MoveRandomly()
    {
        var circleRadius = Random.insideUnitCircle * moveSpeed;
        
        var currentPosition = _rigidbody2D.position;
        
        if (currentPosition.x > _worldBoundaries.x || currentPosition.x < -_worldBoundaries.x || 
            currentPosition.y > _worldBoundaries.y || currentPosition.y < -_worldBoundaries.y)
        {
            _rigidbody2D.velocity = Random.Range(0.2f, 0.5f) * (Vector2.zero - _rigidbody2D.position);
            return;
        }
        
        _rigidbody2D.velocity = new Vector2(circleRadius.x, circleRadius.y);
    }
    
    private void StopMoving()
    {
        _rigidbody2D.velocity = Vector2.zero;
    }

    private void CancelWalking()
    {
        if (_walkCoroutine != null)
        {
            StopCoroutine(_walkCoroutine);
            _walkCoroutine = null;   
        }
        if (_walkWaitingCoroutine != null)
        {
            StopCoroutine(_walkWaitingCoroutine);
            _walkWaitingCoroutine = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.transform.CompareTag("Bounds"))
        {
            StopMoving();
            CancelWalking();
            _walkCoroutine = StartCoroutine(Walking());
        }
    }
}
