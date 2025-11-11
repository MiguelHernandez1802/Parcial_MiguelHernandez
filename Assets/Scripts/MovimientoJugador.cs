using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 7.0f;
    private float limiteHorizontalCalculado;

    void Start()
    {
        limiteHorizontalCalculado = Camera.main.orthographicSize * Camera.main.aspect;
    }

    void Update()
    {
        float entradaHorizontal = Input.GetAxis("Horizontal");

        transform.Translate(Vector3.right * entradaHorizontal * velocidad * Time.deltaTime);

        Vector3 posicionActual = transform.position;
        posicionActual.x = Mathf.Clamp(posicionActual.x, -limiteHorizontalCalculado, limiteHorizontalCalculado);
        transform.position = posicionActual;
    }
}
