using UnityEngine;

public class Proyectil : MonoBehaviour
{
    public float velocidad = 15.0f;
    public AudioClip sonidoDestruccion;

    void Update()
    {
        transform.Translate(Vector3.up * velocidad * Time.deltaTime);

        if (transform.position.y > 15)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Meteorite"))
        {
            AdministradorJuego.Instancia.SumarPuntaje();

            AudioSource.PlayClipAtPoint(sonidoDestruccion, transform.position);

            Destroy(otro.gameObject);
            Destroy(gameObject);
        }
    }
}