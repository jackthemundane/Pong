using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 15;
    [SerializeField] private float maxLaunchSlope = 0.25f;
    [SerializeField] private float maxBounceAngle = 60f;
    [SerializeField] private float launchDelay = 1f;
    [SerializeField] private float speedIncreasePerHit = 2f;

    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private float currentSpeed;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        StartCoroutine(LaunchAfterDelay(RandomUtils.RandomSign()));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Paddle _))
        {
            float normalizedLocationOnPaddle = GetNormalizedHitPosition(collision);
            float angle = normalizedLocationOnPaddle * maxBounceAngle;
            float side = Mathf.Sign(body.position.x - collision.rigidbody.position.x);

            Vector2 direction = MathUtils.DirectionFromAngle(angle);
            direction.x *= side;

            currentSpeed += speedIncreasePerHit;
            body.linearVelocity = direction * currentSpeed;
        }
    }

    private float GetNormalizedHitPosition(Collision2D collision)
    {
        float ballHalf = bodyCollider.bounds.extents.y;
        float paddleHalf = collision.collider.bounds.extents.y;

        float maxOffset = ballHalf + paddleHalf;

        float ballPosition = body.position.y;
        float paddlePosition = collision.rigidbody.position.y;

        float offset = ballPosition - paddlePosition;

        return Mathf.Clamp(offset / maxOffset, -1f, 1f);
    }

    public void Launch(float horizontalDirection)
    {
        Vector2 launchDirection;

        launchDirection = new Vector2(horizontalDirection, Random.Range(-maxLaunchSlope, maxLaunchSlope));
        currentSpeed = baseSpeed;
        body.linearVelocity = launchDirection.normalized * currentSpeed;
    }

    public void ResetBall(float horizontalDirection)
    {
        body.position = Vector2.zero;
        body.linearVelocity = Vector2.zero;
        StartCoroutine(LaunchAfterDelay(horizontalDirection));
    }

    private IEnumerator LaunchAfterDelay(float horizontalDirection)
    {
        yield return new WaitForSeconds(launchDelay);
        Launch(horizontalDirection);
    }
}
