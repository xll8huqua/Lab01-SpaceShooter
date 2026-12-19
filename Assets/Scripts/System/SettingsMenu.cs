using UnityEngine;

namespace Lab01
{
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private GameObject settingsPanel;

        public void OpenSettings()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(true);
        }

        public void CloseSettings()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        }
    }
}
