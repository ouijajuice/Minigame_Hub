using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIFunctions : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
    }

    public void LoadScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    [Tooltip("Will enable a disabled object, and disable an enabled object.")]
    public void EnableOrDisable(GameObject gameObject)
    {
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }

    public void SetActive(GameObject gameObject, bool isActive)
    {
        gameObject.SetActive(isActive);
    }

    public void SetText(TMPro.TextMeshProUGUI textComponent, string text)
    {
        textComponent.text = text;
    }

    public void SetImageColor(UnityEngine.UI.Image imageComponent, Color color)
    {
        imageComponent.color = color;
    }

    public void SetButtonInteractable(UnityEngine.UI.Button buttonComponent, bool isInteractable)
    {
        buttonComponent.interactable = isInteractable;
    }

    public void SetSliderValue(UnityEngine.UI.Slider sliderComponent, float value)
    {
        sliderComponent.value = value;
    }

    public void SetToggleIsOn(UnityEngine.UI.Toggle toggleComponent, bool isOn)
    {
        toggleComponent.isOn = isOn;
    }
}
