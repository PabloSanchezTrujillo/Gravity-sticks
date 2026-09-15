using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference movementAction;
    [SerializeField] private float speed;
    [SerializeField] private Camera mainCamera;

    [Header("Gamepad settings")] 
    [SerializeField] private float distanceFromPlayer = 5f;
    [SerializeField] private float joystickDeadzone = 0.1f;
    [SerializeField] private float rotationSpeed = 5f;

    public enum ControlScheme
    {
        Mouse,
        Gamepad
    }
    
    private ControlScheme _activeScheme;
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
        DetectActiveDevice();

        if (_activeScheme == ControlScheme.Mouse)
        {
            RotateTowardsMouse();
        }
        else
        {
            RotateTowardsJoystick();
        }
    }

    private void DetectActiveDevice()
    {
        // Si el stick del mando o cualquier botón del gamepad se mueve/pulsa
        if (Gamepad.current != null)
        {
            Vector2 stickInput = Gamepad.current.leftStick.ReadValue();
            if (stickInput.sqrMagnitude > 0.1f || Gamepad.current.wasUpdatedThisFrame)
            {
                _activeScheme = ControlScheme.Gamepad;
                return;
            }
        }

        // Si el ratón se mueve o se pulsa alguna tecla/botón
        if (Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 0.1f
            || Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            _activeScheme = ControlScheme.Mouse;
        }
    }

    void FixedUpdate()
    {
        _moveDirection = movementAction.action.ReadValue<Vector2>();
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
        Vector3 direction = mouseWorldPos - transform.position;

        // 4. Calcular el ángulo en grados (eje Z)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 5. Aplicar la rotación
        // NOTA: Restar 90 si el frente del Sprite apunta hacia Arriba (eje Y)
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
    
    private void RotateTowardsJoystick()
    {
        if (Gamepad.current == null) return;

        Vector2 joystickInput = Gamepad.current.rightStick.ReadValue();
        
        if (joystickInput.sqrMagnitude < joystickDeadzone) return;

        // 1. Normalizar la dirección del joystick para mantener siempre la misma distancia
        Vector2 direction = joystickInput.normalized;

        // 2. Calcular la posición objetivo alrededor del jugador en coordenadas del mundo 2D
        Vector3 targetWorldPos = transform.position + (Vector3)(direction * distanceFromPlayer);

        // 3. Convertir esa posición del mundo a píxeles de pantalla
        Vector3 screenPos = mainCamera.WorldToScreenPoint(targetWorldPos);
        Mouse.current.WarpCursorPosition(screenPos);

        // 3. Rotar el personaje hacia la dirección del joystick
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
        
        // Interpola suavemente desde la rotación actual hacia la objetivo
        transform.rotation = Quaternion.Slerp(
            transform.rotation, 
            targetRotation, 
            Time.deltaTime * rotationSpeed
        );
    }
}
