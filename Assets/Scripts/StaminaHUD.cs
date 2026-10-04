using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Climbing;

public class StaminaHUD : MonoBehaviour
{
    public Slider leftStaminaBar;
    public Slider rightStaminaBar;
    public ClimbProvider climbProvider;

    void Update()
    {
        leftStaminaBar.gameObject.SetActive(climbProvider.m_LeftGrabbing);
        rightStaminaBar.gameObject.SetActive(climbProvider.m_RightGrabbing);
        leftStaminaBar.value = climbProvider.m_LeftStamina / climbProvider.m_MaxStamina;
        rightStaminaBar.value = climbProvider.m_RightStamina / climbProvider.m_MaxStamina;
    }
}