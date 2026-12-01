using UnityEngine;

// Guerrero que camina hacia su escudo y reproduce un sonido al alcanzarlo.
[RequireComponent(typeof(AudioSource))]
public class HumanoideReceptor : MonoBehaviour
{
    public enum TipoHumanoide { Tipo1, Tipo2 }

    public TipoHumanoide tipo;
    public EscudoReceptor escudoObjetivo;
    [Tooltip("Posición en la fila delante del escudo: -1, 0 o 1.")]
    public int puesto;
    public float velocidad = 3f;
    public AudioClip sonidoLlegada;

    private AudioSource altavoz;
    private Animator animador;
    private bool moviendo;
    private bool haLlegado;

    private void Awake()
    {
        altavoz = GetComponent<AudioSource>();
        animador = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        // Tocar a un grupo hace moverse al otro.
        if (tipo == TipoHumanoide.Tipo1)
            CuboEmisor.OnCuboColisionaTipo2 += EmpezarAMoverse;
        else
            CuboEmisor.OnCuboColisionaTipo1 += EmpezarAMoverse;
    }

    private void OnDisable()
    {
        if (tipo == TipoHumanoide.Tipo1)
            CuboEmisor.OnCuboColisionaTipo2 -= EmpezarAMoverse;
        else
            CuboEmisor.OnCuboColisionaTipo1 -= EmpezarAMoverse;
    }

    private void EmpezarAMoverse()
    {
        if (moviendo || haLlegado || escudoObjetivo == null) return;
        moviendo = true;
        if (animador != null) animador.SetBool("Corriendo", true);
    }

    private void Update()
    {
        if (!moviendo) return;

        Vector3 destino = escudoObjetivo.PuntoDeLlegada(puesto);
        destino.y = transform.position.y;

        Vector3 direccion = destino - transform.position;
        if (direccion.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direccion);

        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, destino) < 0.05f)
            Llegar();
    }

    private void Llegar()
    {
        moviendo = false;
        haLlegado = true;
        if (animador != null) animador.SetBool("Corriendo", false);
        if (sonidoLlegada != null) altavoz.PlayOneShot(sonidoLlegada);
        Debug.Log($"{name} ha alcanzado {escudoObjetivo.name}");
    }
}
