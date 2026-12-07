using UnityEngine;
using UnityEngine.UI;
using StandVibe.Auth;

namespace StandVibe.UI
{
    public class AuthPanel : MonoBehaviour
    {
        public InputField usernameInput;
        public InputField passwordInput;
        public Text statusText;
        public GameObject authRoot;
        public GameObject menuRoot;

        public void Register()
        {
            AuthManager.Instance.Register(usernameInput.text, passwordInput.text, out var message);
            statusText.text = message;
        }

        public void Login()
        {
            if (AuthManager.Instance.Login(usernameInput.text, passwordInput.text, out var message))
            {
                statusText.text = "Добро пожаловать, " + AuthManager.Instance.CurrentUsername + "!";
                authRoot.SetActive(false);
                menuRoot.SetActive(true);
            }
            else statusText.text = message;
        }
    }
}
