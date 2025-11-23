using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{
    [Header("Movimiento")]
    private Vector2 inputMovimiento;
    public CharacterController characterController;
    public float velocidad = 5f;
    private Vector3 movimientoActual;

    [Header("Salto")]
    private bool inputJump = false;
    private bool estaEnSuelo= true;
    private float fuerzaSalto = 8.0f;
    private float gravedad = -18.6f;
    private float velocidadVertical = 0f;

    [Header("Vista")]
    private Vector2 inputVista;
    public Camera camara;
    private float upDownVistaRango = 50f;
    private float rotacionVertical;
    public float sensibilidad = 0.3f;

    [Header("Disparo")]
    public Transform puntoDisparo;
    public GameObject bala;
    
    public float fuerzaDisparo = 1500f;
    public float tasaDisparo = 0.2f;
    private float tiempoEntreDisparo = 0f;
    public GeneracionEnemigos generacionEnemigos;
    public GeneracionVidas generacionVidas;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        GestionaSalto();
        GestionaMovimiento();
        GestionaRotacion();
        //estaEnSuelo = Physics.OverlapCircle(compruebaSuelo.position, radioEsferaTocaSuelo, layerSuelo);
        
    }
   

    private void OnMove(InputValue inputValue) {
        inputMovimiento = inputValue.Get<Vector2>();
    }
    private void GestionaMovimiento() {
        Vector3 direccionMundo = CalculaDireccionMundo();

        Vector3 movimiento = direccionMundo * velocidad;

        movimiento.y = velocidadVertical;

        characterController.Move(movimiento * Time.deltaTime);
    }
    private void OnJump(InputValue inputValue)
    {
        if(estaEnSuelo)
        {
            inputJump = true;
        }
        
        
    }
    private void GestionaSalto()
    {
        estaEnSuelo = characterController.isGrounded;

        if (estaEnSuelo && velocidadVertical < 0)
        {
            velocidadVertical = -2f;
        }

        if (inputJump && estaEnSuelo)
        {
            velocidadVertical = Mathf.Sqrt(fuerzaSalto * -1f * gravedad);
            inputJump = false;
        }

        velocidadVertical += gravedad * Time.deltaTime;
    }

    

    private void OnLook(InputValue direccionRaton){
        inputVista = direccionRaton.Get<Vector2>();
    }

    private void GestionaRotacion() {
        float rotacionRatonX = inputVista.x * sensibilidad;
        float rotacionRatonY = inputVista.y * sensibilidad;

        AplicaRotacionHorizontal(rotacionRatonX);
        AplicaRotacionVertical(rotacionRatonY);
    }
    private void AplicaRotacionHorizontal(float rotacion) {
        transform.Rotate(0, rotacion,0);
    }
    private void AplicaRotacionVertical(float rotacion) {
        rotacionVertical = Mathf.Clamp(rotacionVertical - rotacion, -upDownVistaRango, upDownVistaRango);
        camara.transform.localRotation = Quaternion.Euler(rotacionVertical,0,0);
    }

    private Vector3 CalculaDireccionMundo()
    {
        Vector3 inputDirection = new Vector3(inputMovimiento.x, 0, inputMovimiento.y);
        Vector3 direccionMundo = transform.TransformDirection(inputDirection);
        return direccionMundo.normalized;
    }
    
    private void OnAttack(InputValue inputValue)
    {
        if(Time.time > tiempoEntreDisparo)
        {
            GameObject nuevaBala;
            nuevaBala = Instantiate(bala, puntoDisparo.position, puntoDisparo.rotation);
            nuevaBala.transform.Rotate(90, 0, 0);
            nuevaBala.GetComponent<Rigidbody>().AddForce(puntoDisparo.forward * fuerzaDisparo);

            tiempoEntreDisparo = Time.time + tasaDisparo;
            Destroy(nuevaBala, 2);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            generacionEnemigos.QuitarVida();
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Curacion"))
        {
            generacionEnemigos.SumarVida();
            generacionVidas.GeneraCaja();
            Destroy(collision.gameObject);
        }
    }
}
