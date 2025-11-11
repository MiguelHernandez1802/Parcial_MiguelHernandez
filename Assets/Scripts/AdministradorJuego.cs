using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AdministradorJuego : MonoBehaviour
{
    public static AdministradorJuego Instancia { get; private set; }

    public Text textoTiempo;
    public Text textoPuntaje;
    public float retrasoReinicio = 1.0f;

    private float tiempoSobrevivido = 0.0f;
    private int meteoritosDestruidos = 0;

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        textoPuntaje.text = "Meteoritos: " + meteoritosDestruidos;
    }

    void Update()
    {
        tiempoSobrevivido += Time.deltaTime;
        textoTiempo.text = "Tiempo: " + tiempoSobrevivido.ToString("F2");
    }

    public void SumarPuntaje()
    {
        meteoritosDestruidos++;
        textoPuntaje.text = "Meteoritos: " + meteoritosDestruidos;
    }

    public void FinDelJuego(AudioClip sonidoImpacto, Vector3 posicion)
    {
        AudioSource.PlayClipAtPoint(sonidoImpacto, posicion);
        Invoke("ReiniciarEscena", retrasoReinicio);
    }

    void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}