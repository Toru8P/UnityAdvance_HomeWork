using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomButtonUtils : MonoBehaviour
{
    public static void TurnOffElement(Button button)
    {
        button.interactable = false;
        button.GetComponentInChildren<TextMeshProUGUI>().SetText("They are alive!");
    }
}
