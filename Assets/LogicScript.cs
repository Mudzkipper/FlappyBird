using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public GameObject gameOverObject;
    public int playerScore = 0;
    public TextMeshProUGUI text;

    [ContextMenu("Increase Score")]

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void increaseScore()
    {
        playerScore = playerScore + 1;
        text.text = playerScore.ToString();
    }

    public void gameOver()
    {
        gameOverObject.SetActive(true);
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
