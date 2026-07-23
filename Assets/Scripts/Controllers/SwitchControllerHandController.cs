using UnityEngine;
using UnityEngine.InputSystem;

public class SwitchControllerHandController : MonoBehaviour
{
    [SerializeField] private InputActionProperty _leftControllerTracking;
    [SerializeField] private InputActionProperty _rightControllerTracking;
    [SerializeField] private GameObject _leftHand;
    [SerializeField] private GameObject _rightHand;
    [SerializeField] private GameObject _leftController;
    [SerializeField] private GameObject _rightController;

    public bool isHandActive;
    private int value;
    private int value2;

    private void TurnOnControllers()
    {
        if (isHandActive)
        {
            isHandActive = false;
            _leftHand.SetActive(false);
            _rightHand.SetActive(false);
            _leftController.SetActive(true);
            _rightController.SetActive(true);
        }
    }

    private void TurnOnHands()
    {
        if (!isHandActive)
        {
            isHandActive = true;
            _leftHand.SetActive(true);
            _rightHand.SetActive(true);
            _leftController.SetActive(false);
            _rightController.SetActive(false);
        }
    }

    private void OnEnable()
    {
        TurnOnControllers();
    }

    private void Update()
    {
        value = _leftControllerTracking.action.ReadValue<int>();
        value2 = _rightControllerTracking.action.ReadValue<int>();

        if (value == 0 && value2 == 0 && !isHandActive)
        {
            TurnOnHands();
        }
        if (value != 0 || value2 != 0 && isHandActive)
        {
            TurnOnControllers();
        }
    }
}
