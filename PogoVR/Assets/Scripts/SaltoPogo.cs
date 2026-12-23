
using UnityEngine;
using System;

[RequireComponent(typeof(Rigidbody))]
public class SaltoPogo : MonoBehaviour
{
    [Header("Salto")]
    public float jumpForce = 10f;
    public event Action OnJump;

    [Header("Movimiento WASD")]
    public float moveSpeed = 5f;

    private Rigidbody rb;
    private Vector3 movimiento;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        movimiento = new Vector3(horizontal, 0f, vertical).normalized;
    }

    void FixedUpdate()
    {
        Vector3 velocidad = rb.linearVelocity;
        velocidad.x = movimiento.x * moveSpeed;
        velocidad.z = movimiento.z * moveSpeed;
        rb.linearVelocity = velocidad;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("SUELO"))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            OnJump?.Invoke();
        }
    }
}
