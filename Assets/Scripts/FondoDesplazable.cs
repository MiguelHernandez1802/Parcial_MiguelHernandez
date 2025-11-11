using UnityEngine;

public class FondoDesplazable : MonoBehaviour
{
    public float velocidadDesplazamiento = 0.1f;
    private Renderer rendererFondo;

    void Start()
    {
        rendererFondo = GetComponent<Renderer>();
    }

    void Update()
    {
        float desplazamientoY = Time.time * velocidadDesplazamiento;
        rendererFondo.material.SetTextureOffset("_BaseMap", new Vector2(0, desplazamientoY));
    }
}