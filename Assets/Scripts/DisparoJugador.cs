using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DisparoJugador : MonoBehaviour
{
    public GameObject prefabProyectil;
    public Transform puntoDeDisparo;
    public AudioClip sonidoDisparo;

    public float cadenciaDeDisparo = 0.5f;
    private float siguienteTiempoDeDisparo = 0.0f;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time > siguienteTiempoDeDisparo)
        {
            siguienteTiempoDeDisparo = Time.time + cadenciaDeDisparo;
            Instantiate(prefabProyectil, puntoDeDisparo.position, puntoDeDisparo.rotation);
            audioSource.PlayOneShot(sonidoDisparo);
        }
    }
}
