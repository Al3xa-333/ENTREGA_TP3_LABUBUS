using UnityEngine;

public class RutaColectivo : MonoBehaviour
{
    [Header("Puntos de la ruta")]
    public Transform[] waypoints;
    
    [Header("Velocidad")]
    public float velocidad = 5f;
    
    private int waypointActual = 0;

    void Update()
{
    if (waypoints.Length == 0) return;

    Transform objetivo = waypoints[waypointActual];
    
    Debug.Log("Yendo a: " + objetivo.position + " desde: " + transform.position);
    
    transform.position = Vector3.MoveTowards(transform.position, objetivo.position, velocidad * Time.deltaTime);
    
    Vector3 direccion = objetivo.position - transform.position;
    direccion.y = 0;
    if (direccion != Vector3.zero)
    {
        Quaternion rotacion = Quaternion.LookRotation(direccion);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacion, Time.deltaTime * 5f);
    }

    if (Vector3.Distance(transform.position, objetivo.position) < 0.5f)
    {
        waypointActual = (waypointActual + 1) % waypoints.Length;
    }
}
}