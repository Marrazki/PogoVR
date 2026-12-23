
using UnityEngine;

public class PogoTransporter : MonoBehaviour
{
    public Rigidbody pogoRigidbody;
    public Transform xrOrigin;
    public float moveSpeed = 3f;

    private Vector3 movimiento;
    private Vector3 posicionAnteriorPogo;

    void Start()
    {
        if (pogoRigidbody == null)
            pogoRigidbody = GetComponent<Rigidbody>();

        if (xrOrigin == null)
        {
            Debug.LogError("Asigna XR Origin.");
            enabled = false;
            return;
        }

        posicionAnteriorPogo = pogoRigidbody.position;
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        movimiento = new Vector3(x, 0f, z).normalized;
    }

    void FixedUpdate()
    {
        if (pogoRigidbody == null) return;

        Vector3 velocidad = pogoRigidbody.linearVelocity;
        velocidad.x = movimiento.x * moveSpeed;
        velocidad.z = movimiento.z * moveSpeed;
        pogoRigidbody.linearVelocity = velocidad;
    }

    void LateUpdate()
    {
        if (pogoRigidbody == null || xrOrigin == null) return;

        Vector3 posicionActualPogo = pogoRigidbody.position;
        Vector3 desplazamiento = posicionActualPogo - posicionAnteriorPogo;

        xrOrigin.position += desplazamiento;

        posicionAnteriorPogo = posicionActualPogo;
    }
}
