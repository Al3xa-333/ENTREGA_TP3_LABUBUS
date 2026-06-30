using UnityEngine;

public class ZonaInteractiva : MonoBehaviour
{
    [Header("Qué escena activa esta zona")]
    public int indiceEscena;

    [Header("Objetos que pulsan para guiar al jugador")]
    public PulsarObjeto[] objetosAPulsar;

    private bool activada = false;

    void OnTriggerEnter(Collider other)
    {
        if (activada) return;
        if (!other.CompareTag("Player")) return;
        Activar();
    }

    public void ActivarManual()
    {
        if (activada) return;
        if (GameManager.instancia == null) return;
        if (!GameManager.instancia.PuedeActivarZona(indiceEscena)) return;
        Activar();
    }

    private void Activar()
    {
        activada = true;
        foreach (var obj in objetosAPulsar)
            if (obj != null) obj.DetenerPulso();
        GameManager.instancia.ActivarDesdeZona(indiceEscena);
    }

    public void Resetear()
    {
        activada = false;
    }
}