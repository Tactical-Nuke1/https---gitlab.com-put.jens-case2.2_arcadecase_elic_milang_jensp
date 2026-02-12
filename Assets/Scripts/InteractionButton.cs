using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class InteractionButton : MonoBehaviour
{
    public InputActionAsset inputActions;
    private InputAction m_shootAction;
    private InputAction m_pauseAction;

    private float lastPressTime = 0f;
    private float doubleTapTime = 0.3f;
    private int tapCount = 0;



    private void Awake()
    {
        m_shootAction = inputActions.FindAction("Shoot");
        m_pauseAction = inputActions.FindAction("Pause");
        
    }

    private void OnEnable()
    {
        m_pauseAction.Enable();

        m_shootAction.Enable();
        m_shootAction.canceled += OnShootCanceled;
       
        m_shootAction.performed += OnShootPerformed; 
    }

    // ---------------- PAUSE ----------------

 

    private void OnDisable()
    {
         m_pauseAction.Disable();

        m_shootAction.performed -= OnShootPerformed;
        m_shootAction.canceled -= OnShootCanceled;
        m_shootAction.Disable();
    }

    private void OnShootPerformed(InputAction.CallbackContext context)
    {
        if (context.interaction is HoldInteraction)
        {
            Debug.Log("Ik word ingehouden");
        }
        else if (context.interaction is MultiTapInteraction)
        {
            Debug.Log("er is twee keer op mij gedrukt met multitap");
        }
        else if (context.interaction is TapInteraction)
        {
            Debug.Log ("Er is op mij gedrukt in de TapInteraction");
        }
    }

    private void OnShootCanceled(InputAction.CallbackContext context)
    {
        
    }

    void Update()
    {
        HandlePause();

        if (m_shootAction.WasPressedThisFrame()) 
        {
            //Debug.Log ("Er is op mij gedrukt shootaction");
        }

        /*if (m_shootAction.WasPressedThisFrame())
        {
            if (Time.time - lastPressTime <= doubleTapTime)
            {
                tapCount++;
            }
            else
            {
                tapCount = 1;
            }

            lastPressTime = Time.time;

            if (tapCount == 2)
            {
                Debug.Log("er is twee keer op mij gedrukt");
                tapCount = 0;
            }
            else
            {
            }
        }*/
    }

    private void HandlePause()
    {
        if (m_pauseAction.WasPressedThisFrame())
        {
            Debug.Log("IK ZIJN OP PAUZE");
        }
    }
}