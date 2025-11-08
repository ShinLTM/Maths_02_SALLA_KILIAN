using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingEnemy : MonoBehaviour
{
    [Header("Mouvement IA")]
    [SerializeField] private float _IARange = 5;

    [Serializable]
    private struct MovementValues
    {
        public float MaxSpeed;
        public float Acceleration;
        public float MaxAcceleration;
    }

    [SerializeField] private MovementValues _FlyingEnemyPhysics = new MovementValues();

    private float _currentHorizontalVelocity = 0.0f;
    [SerializeField] private Rigidbody2D _rigidbody = null;
    private Vector2 _forceToAdd = Vector2.zero;

    [SerializeField] private bool _isStunned = false;
    [SerializeField] private float stunDuration = 1f;


    // Start is called before the first frame update
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        _forceToAdd = Vector2.zero;

        if (!_isStunned)
        {
            FlyingEnemyMouvement();
            _rigidbody.velocity += _forceToAdd;
        }
        else
        {
            _rigidbody.velocity = Vector2.zero;
        }

    }

    private void FlyingEnemyMouvement()
    {
        float maxSpeed = Mathf.Sin(Time.time * _FlyingEnemyPhysics.MaxSpeed) * _IARange;
        _currentHorizontalVelocity = Mathf.MoveTowards(_currentHorizontalVelocity, maxSpeed, _FlyingEnemyPhysics.Acceleration);
        float velocityDelta = _currentHorizontalVelocity - _rigidbody.velocity.x;
        velocityDelta = Mathf.Clamp(velocityDelta, -_FlyingEnemyPhysics.MaxAcceleration, _FlyingEnemyPhysics.MaxAcceleration);
        _forceToAdd.x += velocityDelta;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Bomb bomb = collision.GetComponent<Bomb>();

        if (bomb != null)
        {
            Destroy(bomb.gameObject);
            _isStunned = true;
            Vector2 direction = (transform.position - bomb.transform.position).normalized;

            _rigidbody.AddForce(direction * bomb.KnockbackForce, ForceMode2D.Force);

            StartCoroutine(StunDelay(stunDuration));
        }
    }

    private IEnumerator StunDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        _isStunned = false;
    }
}
