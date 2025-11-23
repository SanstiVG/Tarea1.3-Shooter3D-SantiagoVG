using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GeneracionEnemigos : MonoBehaviour
{
    public Transform[] puntosInicio;
    public GameObject enemigo;
    public GameObject enemigo2;
    public GameManager timerEnemigos;
    private float tasaRefresoEnemigos = 3.0f;
    public float velocidadEnemigo = 3.0f;
    public float dificultadEnemigos = 0f;
    public GameObject jugador;
    public TMP_Text textoVidas;
    public int vidas = 3;
    public Transform puntoJugadorInicio;
    private List<GameObject> enemigosActivos = new List<GameObject>();
    private bool inmune = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       timerEnemigos = FindAnyObjectByType<GameManager>(); 
       StartCoroutine("DificultadEnemigos");
       jugador.GetComponent<CharacterController>();
       textoVidas.text = vidas.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (vidas <= 0)
        {
            SceneManager.LoadScene("Derrota");
        }
        dificultadEnemigos = timerEnemigos.getTimerEnemigos();
        if (dificultadEnemigos > 0 && dificultadEnemigos < 20)
        {
            tasaRefresoEnemigos = 3.0f;
            velocidadEnemigo = 3.0f;
        }
        if (dificultadEnemigos > 21 && dificultadEnemigos < 40)
        {
            tasaRefresoEnemigos = 2.0f;
            velocidadEnemigo = 4.0f;
        }
        if (dificultadEnemigos > 41 && dificultadEnemigos < 60)
        {
            tasaRefresoEnemigos = 1.0f;
            velocidadEnemigo = 5.0f;
        }
    }
    private void GeneraEnemigos()
    {
        GameObject nuevoEnemigo;
        int enemigoAleatorio = Random.Range(0,2);
        int aleatorioPuntosInicio = Random.Range(0,6);

        if (enemigoAleatorio == 0)
        {
            nuevoEnemigo = Instantiate(enemigo, puntosInicio[aleatorioPuntosInicio].position,puntosInicio[aleatorioPuntosInicio].rotation);
        } else
        {
            nuevoEnemigo = Instantiate(enemigo2, puntosInicio[aleatorioPuntosInicio].position,puntosInicio[aleatorioPuntosInicio].rotation);
        }
        
        NavMeshAgent agent = nuevoEnemigo.GetComponent<NavMeshAgent>();
        agent.speed += velocidadEnemigo;
        enemigosActivos.Add(nuevoEnemigo);

    }
    IEnumerator DificultadEnemigos()
    {
        yield return new WaitForSeconds(tasaRefresoEnemigos);
        GeneraEnemigos();
        StartCoroutine("DificultadEnemigos");
    }
    public void SumarVida()
    {
        vidas++;
        textoVidas.text = vidas.ToString();
    }
    public void QuitarVida()
    {
        if(!inmune)
        {
            inmune = true;
            QuitarEnemigos();
            vidas--;
            textoVidas.text = vidas.ToString();
            jugador.GetComponent<CharacterController>().enabled = false;
            jugador.transform.position = puntoJugadorInicio.transform.position;
            jugador.GetComponent<CharacterController>().enabled = true;
            
            timerEnemigos.ReiniciarTimerEnemigos();
            inmune = false;
        }
        
    }
    public void QuitarEnemigos()
    {
        foreach (var enemigo in enemigosActivos)
        {
            if (enemigo != null)
            {
                Destroy(enemigo);
            }
        }
        enemigosActivos.Clear();
    }
}
