using UnityEngine;

public class Jinete : MonoBehaviour
{
    //Public attributes
    public string nombre;
    public int experiencia;

    public Dragon _dragonMontado;

    //public methods
    public void MontarDragón(Dragon dragon)
    {
        _dragonMontado = dragon;
        print("El jinete " + nombre + " ha montado al dragón " + dragon.nombre);
    }

    public void OrdenarVolar()
    {
        if (_dragonMontado != null)
        {
            _dragonMontado.Volar();
        }
    }

}
