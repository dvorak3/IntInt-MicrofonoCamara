using UnityEngine;

// Toca el cuerno la primera vez que cada grupo empieza a moverse.
[RequireComponent(typeof(AudioSource))]
public class CuernoDeGuerra : MonoBehaviour
{
    public AudioClip cuerno;

    private AudioSource altavoz;
    private bool sonoGrupo1;
    private bool sonoGrupo2;

    private void Awake()
    {
        altavoz = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        CuboEmisor.OnCuboColisionaTipo2 += AvisarGrupo1;
        CuboEmisor.OnCuboColisionaTipo1 += AvisarGrupo2;
    }

    private void OnDisable()
    {
        CuboEmisor.OnCuboColisionaTipo2 -= AvisarGrupo1;
        CuboEmisor.OnCuboColisionaTipo1 -= AvisarGrupo2;
    }

    private void AvisarGrupo1() => Tocar(ref sonoGrupo1);

    private void AvisarGrupo2() => Tocar(ref sonoGrupo2);

    private void Tocar(ref bool yaSono)
    {
        if (yaSono || cuerno == null) return;
        yaSono = true;
        altavoz.PlayOneShot(cuerno, 0.6f);
    }
}
