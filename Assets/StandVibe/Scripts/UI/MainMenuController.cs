using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using StandVibe.Auth;

namespace StandVibe.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public Text welcomeText;
        public GameObject menuRoot;
        public GameObject authRoot;

        private void OnEnable()
        {
            if (welcomeText != null && AuthManager.Instance != null)
                welcomeText.text = "StandVibe | " + AuthManager.Instance.CurrentUsername;
        }

        public void Play() => SceneManager.LoadScene("Arena");

        public void Logout()
        {
            AuthManager.Instance.Logout();
            menuRoot.SetActive(false);
            authRoot.SetActive(true);
        }

        public void Quit() => Application.Quit();
    }
}
