using UnityEngine;

public class Meteorito : MonoBehaviour
{
    public float velocidad = 4.0f;
    public AudioClip sonidoImpactoJugador;

    void Update()
    {
        transform.Translate(Vector3.down * velocidad * Time.deltaTime);

        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player"))
        {
            AdministradorJuego.Instancia.FinDelJuego(sonidoImpactoJugador, transform.position);

            Destroy(otro.gameObject);
            Destroy(gameObject);
        }
    }
}
