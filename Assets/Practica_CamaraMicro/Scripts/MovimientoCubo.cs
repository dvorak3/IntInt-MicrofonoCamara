using UnityEngine;
using UnityEngine.InputSystem;

// Mueve el cubo con WASD o las flechas (Input System).
[RequireComponent(typeof(Rigidbody))]
public class MovimientoCubo : MonoBehaviour
{
    public float velocidad = 6f;

    private Rigidbody cuerpo;
    private Vector3 direccion;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        direccion = Vector3.zero;
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) direccion += Vector3.forward;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) direccion += Vector3.back;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) direccion += Vector3.left;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) direccion += Vector3.right;
        direccion.Normalize();
    }

    private void FixedUpdate()
    {
        cuerpo.linearVelocity = direccion * velocidad;
    }
}
