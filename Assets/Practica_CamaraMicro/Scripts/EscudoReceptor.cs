using UnityEngine;

// Objetivo de un grupo de guerreros: reparte los puntos de llegada para que no se solapen.
public class EscudoReceptor : MonoBehaviour
{
    public float separacion = 1.8f;
    public float distanciaDelante = 1.5f;

    public Vector3 PuntoDeLlegada(int puesto)
    {
        // Puestos en fila delante del escudo: centro (0), izquierda (-1) y derecha (1).
        return transform.position + new Vector3(puesto * separacion, 0f, -distanciaDelante);
    }
}
