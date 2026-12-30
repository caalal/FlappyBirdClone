using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public GameObject canvasGameOver;
    public GameObject canvasGameStart;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void gameOver()
    {
        canvasGameOver.SetActive(true);
        Time.timeScale = 0;
    }

    public void gameReset()
    {
        canvasGameOver.SetActive(false);
        SceneManager.LoadScene(0);
    }

    public void gameStart()
    {
        canvasGameStart.SetActive(false);
        Time.timeScale = 1;
    }

    public void gameQuit()
    {
        Application.Quit();
        
    }
}
