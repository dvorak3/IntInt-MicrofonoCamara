using System;
using UnityEngine;

// Lanza un evento cuando el cubo toca a un guerrero.
public class CuboEmisor : MonoBehaviour
{
    public static event Action OnCuboColisionaTipo1;
    public static event Action OnCuboColisionaTipo2;

    private void OnCollisionEnter(Collision collision)
    {
        HumanoideReceptor guerrero = collision.gameObject.GetComponent<HumanoideReceptor>();
        if (guerrero == null) return;

        if (guerrero.tipo == HumanoideReceptor.TipoHumanoide.Tipo1)
            OnCuboColisionaTipo1?.Invoke();
        else
            OnCuboColisionaTipo2?.Invoke();
    }
}
