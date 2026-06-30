using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GazeInteractor : MonoBehaviour
{
    [Header("Puntito del centro")]
    public Image reticulo;

    private Button botonActual;
    private ZonaInteractiva zonaActual;
    private TarjetaSeleccionable tarjetaActual;
    private TarjetaSeleccionable tarjetaAnterior;

    void Awake()
    {
        // Solo persiste una instancia
        if (FindObjectsOfType<GazeInteractor>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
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
        // Asignar la cámara a todos los canvas WorldSpace que no la tengan
        Camera cam = Camera.main;
        if (cam == null) return;
        foreach (Canvas c in FindObjectsOfType<Canvas>())
        {
            if (c.renderMode == RenderMode.WorldSpace && c.worldCamera == null)
                c.worldCamera = cam;
        }
    }

    void Update()
    {
        botonActual = null;
        zonaActual = null;
        tarjetaActual = null;

        if (Camera.main == null) return;

        // RAYCAST 3D — detecta zonas interactivas
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 10f))
            zonaActual = hit.collider.GetComponent<ZonaInteractiva>();

        // RAYCAST UI — detecta tarjetas y botones en paneles
        if (EventSystem.current != null)
        {
            PointerEventData puntero = new PointerEventData(EventSystem.current);
            puntero.position = new Vector2(Screen.width / 2f, Screen.height / 2f);

            List<RaycastResult> resultados = new List<RaycastResult>();
            EventSystem.current.RaycastAll(puntero, resultados);

            foreach (var r in resultados)
            {
                // Busca Button primero
                Button b = r.gameObject.GetComponent<Button>();
                if (b != null)
                {
                    botonActual = b;
                    tarjetaActual = b.GetComponentInParent<TarjetaSeleccionable>();
                    break;
                }
                // Busca TarjetaSeleccionable directo
                TarjetaSeleccionable t = r.gameObject.GetComponent<TarjetaSeleccionable>();
                if (t == null) t = r.gameObject.GetComponentInParent<TarjetaSeleccionable>();
                if (t != null)
                {
                    tarjetaActual = t;
                    break;
                }
            }
        }

        // Si cambiaste de tarjeta, resetea la anterior
        if (tarjetaAnterior != null && tarjetaAnterior != tarjetaActual)
            tarjetaAnterior.ResetearColor();

        // Highlight de la tarjeta actual
        if (tarjetaActual != null)
            tarjetaActual.Highlight();

        tarjetaAnterior = tarjetaActual;

        // Color del reticulo
        if (reticulo != null)
            reticulo.color = (botonActual != null || tarjetaActual != null || zonaActual != null)
                ? Color.yellow : Color.white;

        // Espacio = confirmar
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (botonActual != null)
                botonActual.onClick.Invoke();
            else if (tarjetaActual != null)
                tarjetaActual.Seleccionar();
            else if (zonaActual != null)
                zonaActual.ActivarManual();
        }
    }
}
