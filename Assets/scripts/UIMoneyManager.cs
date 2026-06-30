using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIMoneyManager : MonoBehaviour
{
    public static UIMoneyManager instancia;

    [Header("Panel principal (se oculta hasta que se activa)")]
    public GameObject panelUI;

    [Header("Dinero - Total Restante")]
    [Tooltip("Saldo disponible inicial del jugador")]
    public float dineroInicial = 570000f;
    public TextMeshProUGUI textoSaldo;

    [Header("Textos de categorías (arrancan en $0)")]
    public TextMeshProUGUI textoComida;
    public TextMeshProUGUI textoOcio;
    public TextMeshProUGUI textoEmergencias;

    [Header("Audio Toggle")]
    public AudioSource audioGlobal;
    public Button botonAudio;
    public Image iconoAudio;
    public Sprite spriteAudioActivo;
    public Sprite spriteAudioDesactivado;

    private float dineroActual;
    private float gastoComida = 0f;
    private float gastoOcio = 0f;
    private float gastoEmergencias = 0f;
    private bool audioActivo = true;
    private bool uiMostrada = false;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            // Persistir también el Canvas de la HUD para que se mantenga en todas las escenas
            if (panelUI != null)
                DontDestroyOnLoad(panelUI.transform.root.gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        dineroActual = dineroInicial;
        ActualizarTodosLosTextos();

        if (panelUI != null)
            panelUI.SetActive(false);

        if (botonAudio != null)
            botonAudio.onClick.AddListener(ToggleAudio);

        if (iconoAudio != null && spriteAudioActivo != null)
            iconoAudio.sprite = spriteAudioActivo;
    }

    public void MostrarUI()
    {
        if (uiMostrada) return;
        uiMostrada = true;
        if (panelUI != null)
            panelUI.SetActive(true);
        Debug.Log("[UIMoneyManager] Panel de saldo activado.");
    }

    // Categorías para clasificar cada gasto
    public enum CategoriaGasto { Comida, Ocio, Emergencias, General }

    /// <summary>
    /// Descuenta dinero del total restante y suma al contador de la categoría indicada.
    /// </summary>
    public void DescontarDinero(float monto, CategoriaGasto categoria = CategoriaGasto.General)
    {
        dineroActual -= monto;
        if (dineroActual < 0f) dineroActual = 0f;

        switch (categoria)
        {
            case CategoriaGasto.Comida:
                gastoComida += monto;
                ActualizarTexto(textoComida, gastoComida);
                break;
            case CategoriaGasto.Ocio:
                gastoOcio += monto;
                ActualizarTexto(textoOcio, gastoOcio);
                break;
            case CategoriaGasto.Emergencias:
                gastoEmergencias += monto;
                ActualizarTexto(textoEmergencias, gastoEmergencias);
                break;
        }

        ActualizarTexto(textoSaldo, dineroActual);
        Debug.Log("[UIMoneyManager] Dinero restante: $" + dineroActual);
    }

    private void ActualizarTodosLosTextos()
    {
        ActualizarTexto(textoSaldo, dineroActual);
        ActualizarTexto(textoComida, gastoComida);
        ActualizarTexto(textoOcio, gastoOcio);
        ActualizarTexto(textoEmergencias, gastoEmergencias);
    }

    private void ActualizarTexto(TextMeshProUGUI texto, float monto)
    {
        if (texto == null) return;
        texto.text = FormatearPesos(monto);
    }

    private string FormatearPesos(float monto)
    {
        int entero = Mathf.RoundToInt(monto);
        string numero = entero.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        numero = numero.Replace(",", ".");
        return "$" + numero;
    }

    public void ToggleAudio()
    {
        audioActivo = !audioActivo;
        AudioListener.volume = audioActivo ? 1f : 0f;
        if (audioGlobal != null)
            audioGlobal.mute = !audioActivo;
        if (iconoAudio != null)
            iconoAudio.sprite = audioActivo ? spriteAudioActivo : spriteAudioDesactivado;
        Debug.Log("[UIMoneyManager] Audio: " + (audioActivo ? "activado" : "desactivado"));
    }

    public float ObtenerSaldo() => dineroActual;
}
