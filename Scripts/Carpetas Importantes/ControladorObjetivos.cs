using UnityEngine;

public class ControladorObjetivos : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public float maxHealth = 100f;
    public float vidaDecayendo = 0.5f;

    private float VidaActual;

    void Start()
    {
        VidaActual = maxHealth;
    }

    void Update()
    {
        VidaActual -= vidaDecayendo * Time.deltaTime;

        if (VidaActual <= 0)
        {
            if (gameObject.activeSelf)
            {
                Die();
            }
        }
    }

    public void Tomadaño(float Dañazo)
    {
        if (VidaActual <= 0) return;

        VidaActual -= Dañazo;
        if (VidaActual <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TargetDestroyed();
        }

        Destroy(gameObject);
    }
}