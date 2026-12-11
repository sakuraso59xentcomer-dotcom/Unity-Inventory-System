using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public static Player Instance;
    [SerializeField] private float speed = 5f;
    private Vector2 _input;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        Instance = this;
    }

    private void Update()
    {
        _input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        if (_input.x > 0) transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        else if (_input.x < 0) transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _input * speed;
    }
}