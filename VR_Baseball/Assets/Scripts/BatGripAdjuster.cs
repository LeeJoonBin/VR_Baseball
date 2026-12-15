using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BatGripAdjuster : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform _attach;

    [Header("Input")]
    [SerializeField] private InputActionReference _leftStick;
    [SerializeField] private InputActionReference _rightStick;
    [SerializeField] private InputActionReference _leftTrigger;
    [SerializeField] private InputActionReference _rightTrigger;

    [Header("Speed")]
    [SerializeField] private float _rotateSpeed = 90f;
    [SerializeField] private float _moveSpeed = 0.25f;

    private XRGrabInteractable _grab;
    private GameObject _moveObj;
    private GameObject _turnObj;
    private bool _isAdjusting;

    private void Awake()
    {
        _grab = GetComponent<XRGrabInteractable>();
        Transform locomotion = GameObject.Find("Locomotion")?.transform;
        if (locomotion != null)
        {
            _moveObj = locomotion.Find("Move")?.gameObject;
            _turnObj = locomotion.Find("Turn")?.gameObject;
        }
    }

    private void OnDisable() => SetLocomotionActive(true);

    private void Update()
    {
        if (!_grab.isSelected)
        {
            SetLocomotionActive(true);
            return;
        }

        IXRSelectInteractor hand = _grab.interactorsSelecting[0];
        bool isLeft = hand.handedness == InteractorHandedness.Left;

        InputActionReference trigger = isLeft ? _leftTrigger : _rightTrigger;
        if (!trigger.action.IsPressed())
        {
            SetLocomotionActive(true);
            return;
        }

        SetLocomotionActive(false);

        InputActionReference mainStick = isLeft ? _leftStick : _rightStick;
        InputActionReference subStick = isLeft ? _rightStick : _leftStick;

        Vector2 rotInput = mainStick.action.ReadValue<Vector2>();
        Vector2 posInput = subStick.action.ReadValue<Vector2>();

        float dt = Time.deltaTime;
        if (rotInput.sqrMagnitude > 0.01f)
        {
            float pitch = -rotInput.y * _rotateSpeed * dt;
            float roll = rotInput.x * _rotateSpeed * dt;
            _attach.localRotation *= Quaternion.Euler(pitch, 0f, roll);
        }

        if (posInput.sqrMagnitude > 0.01f)
        {
            Vector3 pos = _attach.localPosition;
            pos.y += posInput.y * _moveSpeed * dt;
            pos.z += posInput.x * _moveSpeed * dt;
            _attach.localPosition = pos;
        }
    }

    private void SetLocomotionActive(bool active)
    {
        if (_isAdjusting == !active) return;
        _isAdjusting = !active;

        if (_moveObj != null) _moveObj.SetActive(active);
        if (_turnObj != null) _turnObj.SetActive(active);
    }
}
