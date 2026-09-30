using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{

    [SerializeField] private float speed = 10;
    [SerializeField] private float maxLaunchSlope = 0.25f;
    [SerializeField] private float maxBounceAngle = 60f;

    private Vector2 launchDirection;
    private Rigidbody2D body;
    private Collider2D bodyCollider;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        launchDirection = new Vector2(RandomUtils.RandomSign(), Random.Range(-maxLaunchSlope, maxLaunchSlope));
        body.linearVelocity = (launchDirection.normalized * speed);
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

            body.linearVelocity = direction * speed;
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

}
