using UnityEngine;

public class GeneracionVidas : MonoBehaviour
{
    public Transform[] puntosInicio;
    public GameObject caja;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GeneraCaja();
    }
    public void GeneraCaja()
    {
        GameObject nuevaCaja;
        int aleatorioPuntosInicio = Random.Range(0,4);

        nuevaCaja = Instantiate(caja, puntosInicio[aleatorioPuntosInicio].position,puntosInicio[aleatorioPuntosInicio].rotation);
    }
}
