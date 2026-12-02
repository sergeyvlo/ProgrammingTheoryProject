using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField InputName;
    public Button confirmButton;    
    
    [SerializeField]
    private int minCharacters = 3;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
        InputName.text = MenuMainManager.Instance.PlayerName;

        ValidateInput(InputName.text);

        // Подписываемся на каждое изменение текста
        InputName.onValueChanged.AddListener(ValidateInput);
    }

    void OnDestroy()
    {
        InputName.onValueChanged.RemoveListener(ValidateInput);
    }
    
    public void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void StartGame()
    {
        MenuMainManager.Instance.PlayerName = InputName.text;
        SceneManager.LoadScene(1);
    }
    
    private void ValidateInput(string text)
    {       
        bool isValid = text.Trim().Length >= minCharacters;

        if (confirmButton)
        {
            confirmButton.interactable = isValid;
        }
    }
}
