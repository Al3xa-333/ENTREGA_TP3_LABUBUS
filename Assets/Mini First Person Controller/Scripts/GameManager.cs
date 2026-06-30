using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [System.Serializable]
    public class Escena
    {
        public string nombre;
        public GameObject[] paneles;
        public AudioClip[] audiosDePanel; // audio para cada panel de la escena
        public GameObject[] objetosQueAparecenAlTerminar;
        public PulsarObjeto[] objetosQueEmpiezanAPulsar;
        public Transform posicionMango;
    }

    [Header("Escenas en orden")]
    public Escena[] escenas;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Resultado Final")]
    public TextMeshProUGUI textoPerfil;

    [Header("Referencia al Mango")]
    public MangoAcompanante scriptMango;

    [Header("UI de Saldo")]
    [Tooltip("Índice de la escena que al terminar muestra el contador de plata arriba.")]
    public int indiceEscenaGastosFijos = 0;

    private int escenaActual = -1;
    private int panelActualEnEscena = -1;
    private int puntosTotales = 0;
    private bool esperandoInput = false;

    void Awake()
    {
        if (instancia == null) instancia = this;
        else Destroy(gameObject);

        foreach (var escena in escenas)
        {
            foreach (var panel in escena.paneles)
                if (panel != null) panel.SetActive(false);
            foreach (var obj in escena.objetosQueAparecenAlTerminar)
                if (obj != null) obj.SetActive(false);
        }
    }

    public bool HayPanelActivo() => esperandoInput;

    public bool PuedeActivarZona(int indiceEscena)
    {
        return !esperandoInput && escenaActual == indiceEscena - 1;
    }

    public void ActivarBienvenida()
    {
        if (escenaActual >= 0) return;
        IniciarEscena(0);
    }

    public void ActivarDesdeZona(int indiceEscena)
    {
        if (escenaActual >= 0)
            foreach (var obj in escenas[escenaActual].objetosQueEmpiezanAPulsar)
                if (obj != null) obj.DetenerPulso();

        if (scriptMango != null && escenas[indiceEscena].posicionMango != null)
            scriptMango.IrA(escenas[indiceEscena].posicionMango.position);

        IniciarEscena(indiceEscena);
    }

    public void ResponderYAvanzar(int puntosDeEstaOpcion)
{
    Debug.Log("BOTÓN CLICKEADO - puntos: " + puntosDeEstaOpcion);
    if (!esperandoInput) return;

    // Cortamos el audio cuando el jugador avanza
    if (audioSource != null) audioSource.Stop();

    esperandoInput = false;
    puntosTotales += puntosDeEstaOpcion;
    Debug.Log("Puntos totales: " + puntosTotales);

    int siguientePanel = panelActualEnEscena + 1;
    if (siguientePanel < escenas[escenaActual].paneles.Length)
        MostrarPanel(escenaActual, siguientePanel);
    else
        TerminarEscenaActual();
}

    private void IniciarEscena(int indice)
    {
        escenaActual = indice;
        panelActualEnEscena = -1;
        MostrarPanel(escenaActual, 0);
    }

    private void MostrarPanel(int indiceEscena, int indicePanel)
    {
        if (panelActualEnEscena >= 0)
        {
            var panelViejo = escenas[indiceEscena].paneles[panelActualEnEscena];
            if (panelViejo != null) panelViejo.SetActive(false);
        }

        panelActualEnEscena = indicePanel;
        var panelNuevo = escenas[indiceEscena].paneles[indicePanel];
        if (panelNuevo != null)
        {
            panelNuevo.SetActive(true);
            esperandoInput = true;
            Debug.Log("Escena " + indiceEscena + " Panel " + indicePanel + " activo");

            // Reproducir audio del panel si existe
            if (audioSource != null && escenas[indiceEscena].audiosDePanel != null
                && indicePanel < escenas[indiceEscena].audiosDePanel.Length
                && escenas[indiceEscena].audiosDePanel[indicePanel] != null)
            {
                audioSource.Stop();
                audioSource.clip = escenas[indiceEscena].audiosDePanel[indicePanel];
                audioSource.Play();
            }
        }
    }

    private void TerminarEscenaActual()
    {
        if (panelActualEnEscena >= 0 && escenaActual >= 0)
        {
            var ultimoPanel = escenas[escenaActual].paneles[panelActualEnEscena];
            if (ultimoPanel != null) ultimoPanel.SetActive(false);
        }

        Debug.Log("Escena " + escenaActual + " terminada");

        foreach (var obj in escenas[escenaActual].objetosQueAparecenAlTerminar)
            if (obj != null) obj.SetActive(true);
        foreach (var obj in escenas[escenaActual].objetosQueEmpiezanAPulsar)
            if (obj != null) obj.EmpezarPulso();

        if (escenaActual == indiceEscenaGastosFijos && UIMoneyManager.instancia != null)
            UIMoneyManager.instancia.MostrarUI();

        if (escenaActual >= escenas.Length - 1)
        {
            TerminarExperiencia();
            return;
        }

        if (scriptMango != null) scriptMango.SeguirAlJugador();
    }

    private void TerminarExperiencia()
    {
        DefinirPerfilFinal();
        if (scriptMango != null) scriptMango.SeguirAlJugador();
    }

    private void DefinirPerfilFinal()
    {
        if (textoPerfil == null) return;
        if (puntosTotales <= 5)
            textoPerfil.text = "¡Tomás, sos un perfil CONSERVADOR! 🛡️";
        else if (puntosTotales <= 9)
            textoPerfil.text = "¡Tomás, sos un perfil EQUILIBRADO! ⚖️";
        else
            textoPerfil.text = "¡Tomás, sos un perfil GASTADOR! 💸";
    }
}