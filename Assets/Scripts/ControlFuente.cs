using UnityEngine;
using TMPro;

public class ControlFuente : MonoBehaviour
{
    public TextMeshProUGUI texto;

    public void CambiarTamano(int nuevoTamano)
    {
        texto.fontSize = nuevoTamano;
    }

    public void CambiarColor(Color nuevoColor)
    {
        texto.color = nuevoColor;
    }
}