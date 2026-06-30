using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI; // Solo sumamos esto para que reconozca el NavMesh del Mango
using System.Collections; // NUEVO: para la corrutina

public class TeleportarEscena : MonoBehaviour
{
    [Header("Escena destino")]
    public string nombreEscena;

    [Header("Nombre del punto de spawn en la escena destino")]
    public string nombrePuntoSpawn = "PuntoSpawn"; // Acá escribís el spot que quieras en el Inspector

    private static string spawnName;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        spawnName = nombrePuntoSpawn; // Memoriza el spot específico de esta puerta
        SceneManager.LoadScene(nombreEscena);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (string.IsNullOrEmpty(spawnName)) return;
        GameObject spawn = GameObject.Find(spawnName);
        if (spawn != null)
        {
            // 1. TU CÓDIGO INTACTO: Mueve a Tomás al spot
            GameObject jugador = GameObject.FindWithTag("Player");
            if (jugador != null)
                jugador.transform.position = spawn.transform.position;

            // 2. LO NUEVO: Busca al Mango y lo tira al MISMO spot (un poquito al costado)
            MangoAcompanante mango = FindObjectOfType<MangoAcompanante>();
            if (mango != null)
            {
                NavMeshAgent agent = mango.GetComponent<NavMeshAgent>();
                Vector3 posicionMango = spawn.transform.position + Vector3.right * 1.5f;

                if (agent != null && agent.isOnNavMesh)
                {
                    agent.Warp(posicionMango); // El Warp es para que no se rompa el piso del Mango
                }
                else
                {
                    mango.transform.position = posicionMango;
                }

                // 3. NUEVO: que te siga apenas entrás a esta escena (ej: el depto).
                // Esperamos un frame para que no te lo pise el propio OnSceneLoaded del Mango.
                StartCoroutine(HacerQueMangoSiga(mango));
            }
        }
        spawnName = null; // Borra la memoria para el próximo viaje
    }

    private IEnumerator HacerQueMangoSiga(MangoAcompanante mango)
    {
        yield return null; // un frame de espera
        mango.SeguirAlJugador();
    }
}