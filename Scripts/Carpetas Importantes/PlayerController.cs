using UnityEngine;

[RequireComponent(typeof(BoxCollider))] 
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    #region Variables
    public Camera PlayerCamera;



    [Header("Controlador Arma")]

    public GameObject[] weapons;

    [Header("Movimiento")]

    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float JumpStr = 7f;

    [Header("Control Camara")]

    public float SensibilidadSpeed = 2f;
    public float LimiteEjeX = 45.0f;

    [Header("Detección de Suelo")]

    public LayerMask groundLayer;
    public float groundCheckDistance = 0.1f;
    private Rigidbody rb;
    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private bool isGrounded;
    private Animator animator;
    private int currentWeaponIndex = 0;
    #endregion

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        SeleccionarArma(0);

    }
    void Update()
    {
      
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SeleccionarArma(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SeleccionarArma(1);
        }

        if (Input.GetMouseButtonDown(0))
        {
            Weapon currentWeapon = weapons[currentWeaponIndex].GetComponent<Weapon>();
            if (currentWeapon != null && weapons[currentWeaponIndex].activeSelf && currentWeapon.BalaPrefab != null && currentWeapon.puntodesalida != null)
            {
                GameObject bulletObject = Instantiate(currentWeapon.BalaPrefab, currentWeapon.puntodesalida.position, currentWeapon.puntodesalida.rotation);
                ControladorBala bala = bulletObject.GetComponent<ControladorBala>();
                if (bala != null)
                {
                    bala.Initialize(currentWeapon.dañoarmadisparo);
                }
            }
        }

        float currentSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = runSpeed;
            animator.SetBool("isRunning", true);
        }
        else
        {
            currentSpeed = walkSpeed;
            animator.SetBool("isRunning", false);
        }

        float moveX = Input.GetAxis("Horizontal") * currentSpeed;
        float moveZ = Input.GetAxis("Vertical") * currentSpeed;
        moveDirection = (transform.forward * moveZ) + (transform.right * moveX);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {

            rb.AddForce(Vector3.up * JumpStr, ForceMode.Impulse);

        }
        AnguloCamaraRotation();
    }

    void SeleccionarArma(int index)
    {
        if (index < 0 || index >= weapons.Length) return;
        currentWeaponIndex = index;
        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].SetActive(i == index);
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive) return;

        CheckEnSuelo();
        MovimientoAplicado();
    }

    void MovimientoAplicado()
    {
        rb.linearVelocity = new Vector3(moveDirection.x, rb.linearVelocity.y, moveDirection.z);
        float horizontalSpeed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;
        animator.SetFloat("Speed", horizontalSpeed);
    }

    void AnguloCamaraRotation()
    {
        transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * SensibilidadSpeed, 0);
        rotationX += -Input.GetAxis("Mouse Y") * SensibilidadSpeed;
        rotationX = Mathf.Clamp(rotationX, -LimiteEjeX, LimiteEjeX);
        PlayerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
    }

    void CheckEnSuelo()
    {
        float halfHeight = GetComponent<BoxCollider>().bounds.extents.y;
        isGrounded = Physics.Raycast(transform.position, Vector3.down, halfHeight + groundCheckDistance, groundLayer);
    }
}