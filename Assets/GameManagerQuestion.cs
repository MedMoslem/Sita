using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManagerQuestion : MonoBehaviour
{
    [Header("Buttons")]
    public Button rightButton;
    public Button falseButton1;
    public Button falseButton2;
    public Button falseButton3;

    [Header("Result Text")]
    public TextMeshProUGUI resultText;

    [Header("Scene Change")]
    public string nextSceneName = "SceneQuestion2";
    public float delayBeforeNextScene = 2f;

    void Start()
    {
        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
        }

        if (rightButton != null)
        {
            rightButton.onClick.AddListener(RightAnswer);
        }

        if (falseButton1 != null)
        {
            falseButton1.onClick.AddListener(FalseAnswer);
        }

        if (falseButton2 != null)
        {
            falseButton2.onClick.AddListener(FalseAnswer);
        }

        if (falseButton3 != null)
        {
            falseButton3.onClick.AddListener(FalseAnswer);
        }
    }

    void RightAnswer()
    {
        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = "Good job!";
        }

        DisableButtons();

        Invoke(nameof(LoadNextScene), delayBeforeNextScene);
    }

    void FalseAnswer()
    {
        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = "False response, try again!";
        }
    }

    void DisableButtons()
    {
        if (rightButton != null) rightButton.interactable = false;
        if (falseButton1 != null) falseButton1.interactable = false;
        if (falseButton2 != null) falseButton2.interactable = false;
        if (falseButton3 != null) falseButton3.interactable = false;
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}