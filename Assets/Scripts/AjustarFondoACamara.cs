using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AjustarFondoACamara : MonoBehaviour
{
    void Awake()
    {
        Camera camara = Camera.main;
        if (!camara.orthographic)
        {
            return;
        }

        float alturaDePantalla = camara.orthographicSize * 3f;
        float anchuraDePantalla = alturaDePantalla * camara.aspect;
        transform.localScale = new Vector3(anchuraDePantalla, alturaDePantalla, 1f);
    }
}
