using UnityEngine;

namespace Lab01
{
    public class QuitButton : MonoBehaviour
    {
        public void QuitGame()
        {
            Application.Quit();
            Debug.Log("QUIT GAME");
        }
    }
}
