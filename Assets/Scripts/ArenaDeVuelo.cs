using UnityEngine;

public class ArenaDeVuelo : MonoBehaviour
{
    //Public attributes
    public string nombre;

    public Jinete _participantes;

    //Public methods
    private void Start()
    {
        InscribirJinete(_participantes);
        Iniciarcarrera();


    }
    public void InscribirJinete(Jinete jinete)
    {
        _participantes = jinete;
        print("Jinete " + jinete.nombre + " inscrito en la arena de vuelo " + nombre);
    }

    public void Iniciarcarrera()
    {
        if (_participantes != null)
        {
            print("La carrera en la arena de vuelo " + nombre + " ha comenzado con el jinete " + _participantes.nombre);
            _participantes.OrdenarVolar();
        }
        else
        {
            print("No hay jinetes inscritos en la arena de vuelo " + nombre);

        }
    }
}   


