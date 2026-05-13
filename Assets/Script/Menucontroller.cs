using UnityEngine;
using UnityEngine.SceneManagement;

public class Menucontroller : MonoBehaviour
{

    public void OpenAR()
    {
        SceneManager.LoadScene("AR");
    }

    public void OpenVR()
    {
        SceneManager.LoadScene("VR");
    }

    public void BackToMenu()
    {
    SceneManager.LoadScene("Menu");
    }
}