using UnityEngine;
using UnityEngine.InputSystem;

// Caminar con WASD o flechas y mirar con el ratón. Clic captura el ratón, Esc lo libera.
[RequireComponent(typeof(CharacterController))]
public class PrimeraPersona : MonoBehaviour
{
    public Transform camara;
    public float velocidad = 5f;
    public float sensibilidad = 0.1f;
    [Tooltip("Desactivar si WASD se usa para otra cosa; las flechas siempre funcionan.")]
    public bool usarWASD = true;

    private CharacterController controlador;
    private float cabeceo;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Mirar();
        Caminar();
    }

    private void Mirar()
    {
        Mouse raton = Mouse.current;
        if (raton == null) return;

        if (raton.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 giro = raton.delta.ReadValue() * sensibilidad;
        transform.Rotate(0f, giro.x, 0f);
        cabeceo = Mathf.Clamp(cabeceo - giro.y, -80f, 80f);
        camara.localRotation = Quaternion.Euler(cabeceo, 0f, 0f);
    }

    private void Caminar()
    {
        Vector3 direccion = Vector3.zero;
        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.upArrowKey.isPressed || (usarWASD && teclado.wKey.isPressed)) direccion += transform.forward;
            if (teclado.downArrowKey.isPressed || (usarWASD && teclado.sKey.isPressed)) direccion -= transform.forward;
            if (teclado.rightArrowKey.isPressed || (usarWASD && teclado.dKey.isPressed)) direccion += transform.right;
            if (teclado.leftArrowKey.isPressed || (usarWASD && teclado.aKey.isPressed)) direccion -= transform.right;
        }
        // SimpleMove aplica la gravedad.
        controlador.SimpleMove(direccion.normalized * velocidad);
    }
}
