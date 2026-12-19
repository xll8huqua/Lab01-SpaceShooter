using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private string gameSceneName;

    public void StartGame()
    {
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(gameSceneName))
        {
            Debug.LogError("Chua nhap ten Game Scene!");
            return;
        }

        SceneManager.LoadScene(gameSceneName);
    }
}
