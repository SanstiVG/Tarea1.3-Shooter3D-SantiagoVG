using UnityEngine;

public class Corazon : MonoBehaviour
{
    public GeneracionEnemigos generacionEnemigos;
    public GeneracionVidas generacionVidas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generacionEnemigos = FindAnyObjectByType<GeneracionEnemigos>();
        generacionVidas = FindAnyObjectByType<GeneracionVidas>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            generacionEnemigos.SumarVida();
            generacionVidas.GeneraCaja();
            Destroy(gameObject);
        } 
    }
}
