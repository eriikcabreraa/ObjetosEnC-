using UnityEngine;

public class Dragon : MonoBehaviour
{
    //Public attributes
    public string nombre;
    public int velocidad;
    public int energia = 3;

    //Private attributes
    private bool _estaCansado;

    //Public methods
    public void Volar()
    {
        if (!_estaCansado)
        {
            velocidad += 1;
            energia--;
            print("El dragón está volando. Velocidad actual: " + velocidad + ". Energía restante: " + energia);
            if (energia <= 0)
            {
                velocidad = 0;
                _estaCansado = true;
                print("El dragón está cansado y necesita descansar.");
            }
        }
    }
    public void Descansar()
    {
        energia = 3;
        _estaCansado = false;
        print("El dragón ha descansado y está listo para volar de nuevo.");
    }
}
