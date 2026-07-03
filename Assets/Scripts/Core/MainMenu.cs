using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject LevelsPannel;

    private void Start()
    {
        if(GameManager.Instance.isNextButtonPressed == true)
        {
            // Do something when the next button was pressed
            LevelsPannel.SetActive(true);
            GameManager.Instance.isNextButtonPressed = false; // Reset the flag
        }
    }
    public void PlayGame()
    {
        Debug.Log("Play Game");
        //SceneManager.LoadScene("");
        LevelsPannel.SetActive(true);
    }

   

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Quit Game");
    }
}
