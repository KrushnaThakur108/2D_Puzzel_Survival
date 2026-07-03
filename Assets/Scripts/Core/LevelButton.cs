using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private string levelName;
 

    public void LoadLevel()
    {
        SceneManager.LoadScene(levelName);
    }


}
