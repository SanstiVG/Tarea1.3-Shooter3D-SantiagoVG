using Unity.VisualScripting;
using UnityEngine;

public class Bala : MonoBehaviour
{
    public GameObject efecto;
    public GameObject efectoEnemigo;
    public Transform balaTransform;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            gameManager.SumarPuntos();
            GameObject nuevoefecto;
            nuevoefecto = Instantiate(efectoEnemigo, collision.transform.position, collision.transform.rotation);
            Destroy(nuevoefecto, 1);
            Destroy(collision.gameObject);
            Destroy(gameObject);
        } else
        {
            GameObject nuevoefecto;
            nuevoefecto = Instantiate(efecto, balaTransform.position, balaTransform.rotation);
            Destroy(nuevoefecto, 1);
            Destroy(gameObject);
        }
        
    }
}
