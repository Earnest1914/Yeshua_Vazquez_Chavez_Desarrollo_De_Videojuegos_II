using UnityEngine;
using UnityEngine.UI;

public class AnimacionEnBucle : MonoBehaviour
{
    [Header("Configuración de sprites")]
    public Sprite[] sprites;
    public float velocidad = 0.1f; 

    private Image imagenUI;
    private int indice = 0;
    private float tiempo = 0f;
    private bool enEjecucion = true; 

    void Start()
    {
        imagenUI = GetComponent<Image>();

        if (sprites.Length > 0)
        {
            imagenUI.sprite = sprites[0];
        }
    }

    void Update()
    {
        if (!enEjecucion || sprites.Length == 0) return;

        tiempo += Time.deltaTime;

        if (tiempo >= velocidad)
        {
            tiempo = 0f;
            indice = (indice + 1) % sprites.Length; 
            imagenUI.sprite = sprites[indice];
        }
    }

    public void PausarAnimacion()
    {
        enEjecucion = false;
    }

    public void ReanudarAnimacion()
    {
        enEjecucion = true;
    }

    public void ToggleAnimacion()
    {
        enEjecucion = !enEjecucion;
    }
}