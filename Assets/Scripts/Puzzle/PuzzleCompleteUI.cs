using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleCompleteUI : MonoBehaviour
{
    public void ContinueGame()
    {
        GameManager.Instance.isNextButtonPressed = true;
        ResetCount();
        Debug.Log("Piece count reset ");
        
        SceneManager.LoadScene("MainMenu");
    }

    public void ResetCount()
    {
        GameData.Instance.ClearCollectedPieces();
    }

}
