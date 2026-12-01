using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// R: los altavoces reproducen lo que capta el micrófono. T: parar.
public class Recorder : MonoBehaviour
{
    public TextMesh estado;
    [Tooltip("Parte del nombre del micrófono a usar (p. ej. Webcam). Vacío: el primero.")]
    public string microfono = "";
    [Tooltip("Segundos del clip circular donde se guarda lo captado.")]
    public int duracionClip = 10;

    private AudioSource[] altavoces;
    private string dispositivo;
    private int frecuencia = 44100;
    private Coroutine arranque;
    private bool activo;

    private void Start()
    {
        // Los AudioSource están en los altavoces, hijos de este objeto.
        altavoces = GetComponentsInChildren<AudioSource>();

        if (Microphone.devices.Length == 0)
        {
            Debug.LogWarning("No se ha encontrado ningún micrófono.");
            Mostrar("Sin micrófono");
            return;
        }

        for (int i = 0; i < Microphone.devices.Length; i++)
            Debug.Log($"Micrófono {i}: {Microphone.devices[i]}");

        dispositivo = ElegirMicrofono();
        if (dispositivo == null)
        {
            // No se usa otro como sustituto: podría ser uno que no se quiere.
            Debug.LogWarning($"No hay ningún micrófono cuyo nombre contenga \"{microfono}\".");
            Mostrar("Micrófono no encontrado");
            return;
        }
        Debug.Log($"Micrófono en uso: {dispositivo}");

        // Si ambos valores son 0, el dispositivo admite cualquier frecuencia.
        Microphone.GetDeviceCaps(dispositivo, out int minima, out int maxima);
        if (maxima > 0) frecuencia = Mathf.Clamp(frecuencia, minima, maxima);

        Mostrar("Parado - pulsa R");
    }

    private string ElegirMicrofono()
    {
        if (string.IsNullOrWhiteSpace(microfono)) return Microphone.devices[0];

        foreach (string nombre in Microphone.devices)
        {
            if (nombre.IndexOf(microfono.Trim(), System.StringComparison.OrdinalIgnoreCase) >= 0)
                return nombre;
        }
        return null;
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null || dispositivo == null) return;

        if (teclado.rKey.wasPressedThisFrame && !activo) Empezar();
        if (teclado.tKey.wasPressedThisFrame && activo) Parar();
    }

    private void Empezar()
    {
        activo = true;
        arranque = StartCoroutine(ReproducirMicrofono());
    }

    private IEnumerator ReproducirMicrofono()
    {
        AudioClip clip = Microphone.Start(dispositivo, true, duracionClip, frecuencia);
        if (clip == null)
        {
            Fallo();
            yield break;
        }

        // Esperar a tener un poco de audio antes de reproducirlo (0,1 s de margen).
        float limite = Time.realtimeSinceStartup + 2f;
        while (Microphone.GetPosition(dispositivo) < frecuencia / 10)
        {
            if (Time.realtimeSinceStartup > limite)
            {
                Fallo();
                yield break;
            }
            yield return null;
        }

        foreach (AudioSource altavoz in altavoces)
        {
            altavoz.clip = clip;
            altavoz.loop = true;
            altavoz.Play();
        }
        Mostrar("En directo - pulsa T para parar");
    }

    private void Fallo()
    {
        Debug.LogWarning($"No se pudo captar audio de {dispositivo}.");
        Microphone.End(dispositivo);
        activo = false;
        Mostrar("Error de micrófono");
    }

    private void Parar()
    {
        if (arranque != null) StopCoroutine(arranque);
        Microphone.End(dispositivo);
        foreach (AudioSource altavoz in altavoces)
        {
            altavoz.Stop();
            altavoz.clip = null;
        }
        activo = false;
        Mostrar("Parado - pulsa R");
    }

    private void OnDisable()
    {
        if (activo) Parar();
    }

    private void Mostrar(string texto)
    {
        if (estado != null) estado.text = texto;
    }
}
