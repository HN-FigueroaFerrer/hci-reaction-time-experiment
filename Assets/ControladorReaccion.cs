using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ControladorReaccion : MonoBehaviour
{
    private Renderer rend;
    private bool esperandoClic = false;
    private float tiempoInicio;

    private string nombreArchivo = "resultados_experimento.txt";
    private int numIntento = 1;

    void Start()
    {
        rend = GetComponent<Renderer>();

        if (!File.Exists(nombreArchivo))
        {
            File.WriteAllText(nombreArchivo, "Intento,TiempoReaccion\n");
        }

        IniciarPrueba();
    }

    void IniciarPrueba()
    {
        esperandoClic = false;
        rend.material.color = Color.white;

        float tiempoEspera = Random.Range(2.0f, 5.0f);

        Invoke("PonerRojo", tiempoEspera);
    }

    void PonerRojo()
    {
        rend.material.color = Color.red;
        tiempoInicio = Time.time;
        esperandoClic = true;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (esperandoClic == true)
            {
                float tiempoReaccion = Time.time - tiempoInicio;

                Debug.Log("Tu tiempo de reacción fue de: " + tiempoReaccion);

                string lineaDeDatos = numIntento + "," + tiempoReaccion + "\n";
                File.AppendAllText(nombreArchivo, lineaDeDatos);

                numIntento++;

                IniciarPrueba();
            }

            else
            {
                Debug.Log("El cubo seguía en blanco, te apuraste. Intenta de nuevo.");
                CancelInvoke("PonerRojo");
                IniciarPrueba();
            }
        }
    }
}