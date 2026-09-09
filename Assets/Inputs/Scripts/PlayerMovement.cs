using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference movementAction;
    [SerializeField] private float speed;
    [SerializeField] private Camera mainCamera;
    
    private Vector2 _moveDirection;
    private Rigidbody2D _rigidbody2D;
    private Transform _transform;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        _moveDirection = movementAction.action.ReadValue<Vector2>();

        if (movementAction.action.enabled)
        {
            RotateTowardsMouse();
            // _transform.LookAt(Mouse.current.position.ReadValue());
        }
    }

    void FixedUpdate()
    {
        _rigidbody2D.linearVelocity = _moveDirection * speed;
    }

    private void RotateTowardsMouse()
    {
        // 1. Obtener la posición del ratón en píxeles de pantalla
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        // 2. Convertir la posición de pantalla a coordenadas del mundo 2D
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(
            mouseScreenPos.x, 
            mouseScreenPos.y, 
            -mainCamera.transform.position.z
        ));

        // 3. Calcular la dirección desde el objeto hacia el ratón
        Vector2 direction = (Vector2)mouseWorldPos - (Vector2)transform.position;

        // 4. Calcular el ángulo en grados (eje Z)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 5. Aplicar la rotación
        // NOTA: Resta 90f si el frente del Sprite apunta hacia Arriba (eje Y)
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
}
