using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.AI.Navigation;

public class MangoAcompanante : MonoBehaviour
{
    public Transform jugador;
    public float distanciaParaHablar = 2.5f;
    [Range(1, 20)]
    public float velocidad = 5f;
    [Range(1, 10)]
    public float distanciaMinima = 3f;

    public System.Action onLlegoAlSpot;

    private NavMeshAgent agent;
    private bool yaHablo = false;
    private bool yendoASpot = false;
    private bool siguiendoJugador = false;

    // Detección de trabado
    private float tiempoTrabado = 0f;
    private Vector3 ultimaPosicion;
    private const float TIEMPO_LIMITE_TRABADO = 3f;

    void Awake()
    {
        if (FindObjectOfType<MangoAcompanante>() != null && FindObjectOfType<MangoAcompanante>() != this)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = true;
            agent.speed = velocidad;
            agent.updateRotation = false;
        }
    }

    void OnEnable()  { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        yaHablo = false;
        yendoASpot = false;
        onLlegoAlSpot = null;
        tiempoTrabado = 0f;
        StartCoroutine(InicializarEnEscena());
    }

    private IEnumerator InicializarEnEscena()
    {
        // Reconstruir NavMesh de la escena nueva
        NavMeshSurface surface = FindObjectOfType<NavMeshSurface>();
        if (surface != null) surface.BuildNavMesh();

        agent.enabled = false;
        yield return null;
        yield return null;
        agent.enabled = true;
        yield return null;

        GameObject spawn = GameObject.Find("spotjugador");
        if (spawn != null && jugador != null)
            jugador.position = spawn.transform.position + Vector3.right * 1.5f;

        Vector3[] candidatos = new Vector3[]
        {
            spawn != null ? spawn.transform.position : transform.position,
            jugador != null ? jugador.position : transform.position,
            transform.position
        };

        for (int i = 0; i < 30; i++)
        {
            foreach (Vector3 posBase in candidatos)
            {
                NavMeshHit hit;
                if (NavMesh.SamplePosition(posBase, out hit, 15f, NavMesh.AllAreas))
                {
                    agent.Warp(hit.position);
                    if (agent.isOnNavMesh) goto encontrado;
                }
            }
            yield return null;
        }
        encontrado:

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("[Mango] No se pudo ubicar en el NavMesh.");
            yield break;
        }

        ultimaPosicion = transform.position;

        if (GameManager.instancia == null)
        {
            siguiendoJugador = true;
            agent.isStopped = false;
        }
        else
        {
            siguiendoJugador = false;
            agent.isStopped = true;
        }
    }

    void Update()
    {
        if (jugador == null || agent == null || !agent.isOnNavMesh) return;

        if (!yaHablo && GameManager.instancia != null)
        {
            float dist = Vector3.Distance(transform.position, jugador.position);
            if (dist <= distanciaParaHablar)
            {
                yaHablo = true;
                GameManager.instancia?.ActivarBienvenida();
            }
        }

        // Alejar si el jugador está encima
        float distanciaActual = Vector3.Distance(transform.position, jugador.position);
        if (distanciaActual < 1f && !yendoASpot)
        {
            Vector3 dir = transform.position - jugador.position;
            dir.y = 0;
            agent.isStopped = false;
            agent.SetDestination(transform.position + dir.normalized * 3f);
            return;
        }

        if (yendoASpot)
        {
            agent.isStopped = false;
            if (agent.remainingDistance < 0.5f && !agent.pathPending)
            {
                yendoASpot = false;
                agent.isStopped = true;
                Vector3 dir = jugador.position - transform.position;
                dir.y = 0;
                if (dir != Vector3.zero)
                    transform.rotation = Quaternion.LookRotation(dir);
                onLlegoAlSpot?.Invoke();
                onLlegoAlSpot = null;
            }
            return;
        }

        if (siguiendoJugador)
        {
            float distAlJugador = Vector3.Distance(transform.position, jugador.position);
            if (distAlJugador > distanciaMinima)
            {
                Vector3 destino = jugador.position - jugador.forward * distanciaMinima;
                agent.isStopped = false;
                agent.SetDestination(destino);

                // Detección de trabado
                if (agent.velocity.magnitude < 0.1f)
                {
                    tiempoTrabado += Time.deltaTime;
                    if (tiempoTrabado >= TIEMPO_LIMITE_TRABADO)
                    {
                        Debug.Log("[Mango] Trabado — teletransportando cerca del jugador");
                        TeleportarCercaDelJugador();
                        tiempoTrabado = 0f;
                    }
                }
                else
                {
                    tiempoTrabado = 0f;
                }
            }
            else
            {
                agent.isStopped = true;
                tiempoTrabado = 0f;
            }

            Vector3 vel = agent.velocity;
            vel.y = 0;
            if (vel.magnitude > 0.1f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(vel), Time.deltaTime * 10f);
            }
            return;
        }

        // Parado — mira al jugador
        Vector3 direccion = jugador.position - transform.position;
        direccion.y = 0;
        if (direccion != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direccion), Time.deltaTime * 5f);
    }

    private void TeleportarCercaDelJugador()
    {
        Vector3 destino = jugador.position - jugador.forward * distanciaMinima;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(destino, out hit, 5f, NavMesh.AllAreas))
            agent.Warp(hit.position);
    }

    public void SeguirAlJugador()
    {
        siguiendoJugador = true;
        yendoASpot = false;
        tiempoTrabado = 0f;
        if (agent != null && agent.isOnNavMesh) agent.isStopped = false;
        Debug.Log("Mango: siguiendo al jugador");
    }

    public void IrA(Vector3 destino)
    {
        siguiendoJugador = false;
        yendoASpot = true;
        tiempoTrabado = 0f;
        agent.isStopped = false;
        agent.speed = velocidad;
        agent.SetDestination(destino);
        Debug.Log("Mango yendo a spot: " + destino);
    }
}
