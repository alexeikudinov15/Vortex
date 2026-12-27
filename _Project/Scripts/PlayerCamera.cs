using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Mirror; // Обязательно подключаем Mirror
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class PlayerCamera : NetworkBehaviour // Наследуемся от NetworkBehaviour вместо MonoBehaviour
{
    [Header("Объекты")]
    [SerializeField] private Transform playerBody;
    [SerializeField] private Transform cameraTransform;

    [Header("Ввод (ПК)")]
    [SerializeField] private InputActionReference mouseLookAction;

    [Header("Чувствительность")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float touchSensitivity = 0.2f;

    [Header("Зона свайпа на телефоне")]
    [Range(0f, 1f)]
    [SerializeField] private float rightZoneStart = 0.5f;

    private float yaw;
    private float pitch;
    private int lookFingerId = -1;

    private void Awake()
    {
        if (playerBody != null)
            yaw = playerBody.eulerAngles.y;

        // По умолчанию выключаем камеру и звук у префаба при спавне,
        // чтобы чужие игроки не перехватывали экран
        if (cameraTransform != null)
        {
            cameraTransform.gameObject.SetActive(false);
        }
    }

    // Этот метод Mirror вызывает ТОЛЬКО для вашего локального игрока!
    public override void OnStartLocalPlayer()
    {
        // Включаем камеру только для себя
        if (cameraTransform != null)
        {
            cameraTransform.gameObject.SetActive(true);
        }

        // Включаем ввод только для себя
        mouseLookAction.action.Enable();
        EnhancedTouchSupport.Enable();

#if UNITY_STANDALONE || UNITY_EDITOR
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
#endif
    }

    private void OnDisable()
    {
        // Выключаем ввод, только если это был наш локальный игрок
        if (isLocalPlayer)
        {
            mouseLookAction.action.Disable();
            EnhancedTouchSupport.Disable();
        }
    }

    private void Update()
    {
        // Если это чужой персонаж — ничего не делаем, выходим из Update
        if (!isLocalPlayer) return;

        Vector2 delta = Application.isMobilePlatform
            ? GetTouchDelta() * touchSensitivity
            : mouseLookAction.action.ReadValue<Vector2>() * mouseSensitivity;

        yaw += delta.x;
        pitch = Mathf.Clamp(pitch - delta.y, -89f, 89f);

        if (playerBody != null)
            playerBody.rotation = Quaternion.Euler(0f, yaw, 0f);

        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private Vector2 GetTouchDelta()
    {
        foreach (var touch in Touch.activeTouches)
        {
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began && lookFingerId == -1)
            {
                if (touch.screenPosition.x >= Screen.width * rightZoneStart)
                    lookFingerId = touch.finger.index;
            }

            if (touch.finger.index == lookFingerId)
            {
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                    touch.phase == UnityEngine.InputSystem.TouchPhase.Canceled)
                {
                    lookFingerId = -1;
                    return Vector2.zero;
                }

                return touch.delta;
            }
        }

        return Vector2.zero;
    }
}
