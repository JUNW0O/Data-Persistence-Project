using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;



#if UNITY_EDITOR
using UnityEditor;
#endif

// Set UI after some initialization
[DefaultExecutionOrder(1000)]
public class MenuHandler : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;
    public TMP_InputField inputField;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowBestScore();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void ShowBestScore()
    {
        string bestPlayer = GameManager.Instance.bestPlayer;
        int bestScore = GameManager.Instance.bestScore;

        bestScoreText.text = $"Best Score : {bestPlayer} : {bestScore}";
    }

    public void StartGame()
    {
        GameManager.Instance.playerName = inputField.text;
        
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
