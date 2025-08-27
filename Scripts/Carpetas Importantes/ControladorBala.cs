using UnityEngine;

public class ControladorBala : MonoBehaviour
{
    public float velocidadBala;
    public float tiempoqueExistalaBala;

    private float bulletDamage; 

    public void Initialize(float daño)
    {
        this.bulletDamage = daño;
    }

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * velocidadBala;
        Destroy(gameObject, tiempoqueExistalaBala);
    }

    void OnCollisionEnter(Collision chocó)
    {
        ControladorObjetivos target = chocó.gameObject.GetComponent<ControladorObjetivos>();

        if (target != null)
        {
            target.Tomadaño(bulletDamage);
        }

        Destroy(gameObject);
    }
}