using UnityEngine;

public class GeneradorMeteoritos : MonoBehaviour
{
    public GameObject prefabMeteorito;
    public float tasaDeGeneracion = 1.5f;
    public float rangoHorizontal = 5.0f;

    void Start()
    {
        InvokeRepeating("GenerarMeteorito", tasaDeGeneracion, tasaDeGeneracion);
    }

    void GenerarMeteorito()
    {
        float xAleatorio = Random.Range(-rangoHorizontal, rangoHorizontal);
        Vector3 posicionDeGeneracion = new Vector3(xAleatorio, transform.position.y, transform.position.z);
        Instantiate(prefabMeteorito, posicionDeGeneracion, Quaternion.identity);
    }
}