using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float timer = 0f;
    public TMP_Text textoTimer;
    public int puntos = 0;
    public TMP_Text textoPuntos;

    void Start()
    {
        textoPuntos.text = puntos.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        textoTimer.text = timer.ToString("f1"); 
        
    }
    
    public float getTimerEnemigos()
    {
        return timer;
    }
    public void ReiniciarTimerEnemigos()
    {
        timer = 0f;
    }
    public void SumarPuntos()
    {
        puntos++;
        textoPuntos.text = puntos.ToString();
    }
    
}
