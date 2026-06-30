using UnityEngine;
using System.Collections;

public class PulsarObjeto : MonoBehaviour
{
    [Header("Configuración del pulso (escala)")]
    public float velocidad = 2f;
    public float escalaMin = 1f;
    public float escalaMax = 1.15f;

    [Header("Glow - Point Light violeta")]
    [Tooltip("Arrastrá acá el Point Light hijo del objeto")]
    public Light luzGlow;
    public float intensidadGlowMin = 0.5f;
    public float intensidadGlowMax = 2.5f;

    [Header("Oscurecimiento de la escena")]
    [Tooltip("Arrastrá acá la Directional Light principal de la escena")]
    public Light luzEscena;
    [Range(0f, 1f)]
    public float intensidadOscura = 0.06f;
    public float velocidadTransicion = 1.5f;

    [Header("Aparición automática")]
    [Tooltip("Si está activo, el objeto aparece solo después del delay")]
    public bool autoIniciar = false;
    public float delayAparicion = 5f;

    private Vector3 escalaOriginal;
    private float intensidadLuzOriginal;
    private bool pulsando = false;
    private Coroutine corrutinaCambioLuz;

    void Awake()
    {
        escalaOriginal = transform.localScale;

        if (luzEscena != null)
            intensidadLuzOriginal = luzEscena.intensity;

        if (luzGlow != null)
            luzGlow.enabled = false;

        if (autoIniciar && delayAparicion > 0f)
            SetRenderers(false);
    }

    void Start()
    {
        if (autoIniciar)
            StartCoroutine(AparecerConDelay());
    }

    private IEnumerator AparecerConDelay()
    {
        yield return new WaitForSeconds(delayAparicion);
        SetRenderers(true);
        EmpezarPulso();
    }

    private void SetRenderers(bool activo)
    {
        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = activo;
    }

    void Update()
    {
        if (!pulsando) return;

        float escala = Mathf.Lerp(escalaMin, escalaMax,
            (Mathf.Sin(Time.time * velocidad) + 1f) / 2f);
        transform.localScale = escalaOriginal * escala;

        if (luzGlow != null)
        {
            luzGlow.intensity = Mathf.Lerp(intensidadGlowMin, intensidadGlowMax,
                (Mathf.Sin(Time.time * velocidad * 1.3f) + 1f) / 2f);
        }
    }

    public void EmpezarPulso()
    {
        // Capturar intensidad actual antes de oscurecer
        if (luzEscena != null)
            intensidadLuzOriginal = luzEscena.intensity;

        pulsando = true;

        if (luzGlow != null)
            luzGlow.enabled = true;

        if (corrutinaCambioLuz != null) StopCoroutine(corrutinaCambioLuz);
        corrutinaCambioLuz = StartCoroutine(TransicionarLuzEscena(intensidadOscura));
    }

    public void DetenerPulso()
    {
        pulsando = false;
        transform.localScale = escalaOriginal;

        if (luzGlow != null)
            luzGlow.enabled = false;

        if (corrutinaCambioLuz != null) StopCoroutine(corrutinaCambioLuz);
        corrutinaCambioLuz = StartCoroutine(TransicionarLuzEscena(intensidadLuzOriginal));
    }

    private IEnumerator TransicionarLuzEscena(float intensidadObjetivo)
    {
        if (luzEscena == null) yield break;

        float inicio = luzEscena.intensity;
        float tiempo = 0f;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime * velocidadTransicion;
            luzEscena.intensity = Mathf.Lerp(inicio, intensidadObjetivo, tiempo);
            yield return null;
        }

        luzEscena.intensity = intensidadObjetivo;
    }
}
