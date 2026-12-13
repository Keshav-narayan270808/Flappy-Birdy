using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LogicScript : MonoBehaviour

{
    public Text scoreText;
    public int playerscore;
    public GameObject GameOver;
    public GameObject GameMainMenu;
    public GameObject Bird;
    public PipesBehaviour pipes;
    [ContextMenu("Add Score")]
    public void addscore()
    {
        playerscore = playerscore + 1;
        scoreText.text =  playerscore.ToString();
    }
    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void GameOverMenu()
    {
        GameOver.SetActive(true);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 0;
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Flappy");
        Time.timeScale = 1;
    }
    public void QuitGame()
    {
        Application.Quit();
    }

}