using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

// Pantalla con la webcam. S: iniciar. O: pausar. P: detener. X: capturar un fotograma.
[RequireComponent(typeof(Renderer))]
public class TV : MonoBehaviour
{
    public TextMesh estado;
    [Tooltip("Parte del nombre de la cámara a usar. Vacío: la primera.")]
    public string camara = "";

    private Material tvMaterial;
    private Color colorApagado;
    private WebCamTexture webcamTexture;
    private string savePath;
    private int captureCounter = 1;
    // Capturas conservadas en memoria como imágenes fijas.
    private readonly List<Texture2D> capturas = new List<Texture2D>();

    private void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;
        colorApagado = tvMaterial.color;

        WebCamDevice[] dispositivos = WebCamTexture.devices;
        if (dispositivos.Length == 0)
        {
            Debug.LogWarning("No se ha encontrado ninguna cámara.");
            Mostrar("Sin cámara");
            return;
        }

        for (int i = 0; i < dispositivos.Length; i++)
            Debug.Log($"Cámara {i}: {dispositivos[i].name}");

        string nombre = ElegirCamara(dispositivos);
        if (nombre == null)
        {
            Debug.LogWarning($"No hay ninguna cámara cuyo nombre contenga \"{camara}\".");
            Mostrar("Cámara no encontrada");
            return;
        }
        Debug.Log($"Cámara en uso: {nombre}");
        webcamTexture = new WebCamTexture(nombre);

        savePath = Path.Combine(Application.persistentDataPath, "Capturas");
        Directory.CreateDirectory(savePath);
        // Continuar la numeración para no sobrescribir capturas anteriores.
        while (File.Exists(RutaCaptura(captureCounter))) captureCounter++;
        Debug.Log($"Las capturas se guardan en: {savePath}");

        Mostrar("Cámara apagada - pulsa S");
    }

    private string ElegirCamara(WebCamDevice[] dispositivos)
    {
        if (string.IsNullOrWhiteSpace(camara)) return dispositivos[0].name;

        foreach (WebCamDevice dispositivo in dispositivos)
        {
            if (dispositivo.name.IndexOf(camara.Trim(), System.StringComparison.OrdinalIgnoreCase) >= 0)
                return dispositivo.name;
        }
        return null;
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null || webcamTexture == null) return;

        if (teclado.sKey.wasPressedThisFrame) Iniciar();
        if (teclado.oKey.wasPressedThisFrame) Pausar();
        if (teclado.pKey.wasPressedThisFrame) Detener();
        if (teclado.xKey.wasPressedThisFrame) Capturar();
    }

    private void Iniciar()
    {
        tvMaterial.mainTexture = webcamTexture;
        tvMaterial.color = Color.white;
        webcamTexture.Play();
        Mostrar("Cámara en directo - O pausa, P detiene, X foto");
    }

    private void Pausar()
    {
        if (!webcamTexture.isPlaying) return;
        webcamTexture.Pause();
        Mostrar("Cámara en pausa - pulsa S");
    }

    private void Detener()
    {
        webcamTexture.Stop();
        tvMaterial.mainTexture = null;
        tvMaterial.color = colorApagado;
        Mostrar("Cámara apagada - pulsa S");
    }

    private void Capturar()
    {
        // Hasta que llega el primer fotograma, la textura mide 16x16.
        if (!webcamTexture.isPlaying || webcamTexture.width <= 16)
        {
            Debug.LogWarning("Para capturar, la cámara debe estar en directo.");
            return;
        }

        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();
        capturas.Add(snapshot);

        string ruta = RutaCaptura(captureCounter);
        File.WriteAllBytes(ruta, snapshot.EncodeToPNG());
        captureCounter++;
        Debug.Log($"Captura guardada en {ruta} ({capturas.Count} en memoria)");
    }

    private string RutaCaptura(int numero) => Path.Combine(savePath, numero + ".png");

    private void Mostrar(string texto)
    {
        if (estado != null) estado.text = texto;
    }

    private void OnDestroy()
    {
        if (webcamTexture != null) webcamTexture.Stop();
        foreach (Texture2D captura in capturas) Destroy(captura);
        if (tvMaterial != null) Destroy(tvMaterial);
    }
}
