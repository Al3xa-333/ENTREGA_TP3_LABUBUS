using UnityEngine;

public class MirarAlJugador : MonoBehaviour
{
    [Header("¿A quién seguimos?")]
    public Transform modeloMango;
    public float alturaFlotado = 1.5f;
    public float distanciaAdelante = 0.5f; // qué tan adelante del Mango flota
    public float velocidadSuavizado = 10f;

    private Transform camaraPrincipal;

    void Start()
    {
        camaraPrincipal = Camera.main.transform;
    }

    void Update()
    {
        if (modeloMango != null)
        {
            // Flota arriba y adelante del Mango
            Vector3 posicionObjetivo = modeloMango.position 
                + Vector3.up * alturaFlotado 
                + modeloMango.forward * distanciaAdelante;
                
            transform.position = Vector3.Lerp(transform.position, posicionObjetivo, Time.deltaTime * velocidadSuavizado);
        }

        if (camaraPrincipal != null)
        {
            transform.LookAt(transform.position + camaraPrincipal.rotation * Vector3.forward,
                             camaraPrincipal.rotation * Vector3.up);
        }
    }
}