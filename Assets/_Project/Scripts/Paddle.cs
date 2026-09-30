using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Paddle : MonoBehaviour
{

    [SerializeField] private float speed = 10;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private float upperLimit = 3.5f;
    [SerializeField] private float lowerLimit = -3.5f;

    private Rigidbody2D body;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float input;
        input = moveAction.action.ReadValue<float>();

        Vector2 target = body.position + Vector2.up * input * speed * Time.fixedDeltaTime;

        target.y = Mathf.Clamp(target.y, lowerLimit, upperLimit);

        body.MovePosition(target);
    }

}
