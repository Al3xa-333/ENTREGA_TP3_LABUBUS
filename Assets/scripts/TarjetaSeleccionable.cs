using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TarjetaSeleccionable : MonoBehaviour
{
    [Header("RawImage de la tarjeta")]
    public RawImage imagenTarjeta;

    [Header("Texturas")]
    public Texture texturaBase;
    public Texture texturaHover;
    public Texture texturaSeleccionada;

    [Header("Puntos de esta opción")]
    public int puntos;

    [Header("Costo en dinero de esta opción")]
    [Tooltip("Cuánto se descuenta del saldo al elegir esta tarjeta. Ponelo en 0 si no tiene costo.")]
    public float costo = 0f;

    [Tooltip("A qué categoría pertenece este gasto (Comida, Ocio, Emergencias o General)")]
    public UIMoneyManager.CategoriaGasto categoria = UIMoneyManager.CategoriaGasto.General;

    private bool seleccionada = false;

    void Awake()
    {
        if (imagenTarjeta == null)
            imagenTarjeta = GetComponent<RawImage>();
    }

    void Start()
    {
        if (imagenTarjeta != null && texturaBase != null)
            imagenTarjeta.texture = texturaBase;
    }

    public void Highlight()
    {
        if (imagenTarjeta == null) imagenTarjeta = GetComponent<RawImage>();
        if (seleccionada) return;
        if (imagenTarjeta != null && texturaHover != null)
            imagenTarjeta.texture = texturaHover;
    }

    public void Seleccionar()
    {
        if (seleccionada) return;
        seleccionada = true;

        if (imagenTarjeta != null && texturaSeleccionada != null)
            imagenTarjeta.texture = texturaSeleccionada;

        StartCoroutine(AvanzarDespues());
    }

    private IEnumerator AvanzarDespues()
    {
        yield return new WaitForSeconds(1f);

        // Descontar dinero del saldo si hay UIMoneyManager en escena
        if (UIMoneyManager.instancia != null && costo > 0f)
            UIMoneyManager.instancia.DescontarDinero(costo, categoria);

        GameManager.instancia.ResponderYAvanzar(puntos);
    }

    public void ResetearColor()
    {
        if (seleccionada) return;
        if (imagenTarjeta != null && texturaBase != null)
            imagenTarjeta.texture = texturaBase;
    }
}