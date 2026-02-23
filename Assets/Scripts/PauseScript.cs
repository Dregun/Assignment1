using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseScript : MonoBehaviour
{
    public GameObject gameScreen;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameScreen.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }
    public void ResumeGame()
    {
        gameScreen.SetActive(true);
        this.gameObject.SetActive(false);
    }
    public void LoadScene(int index)
    {
        CharacterSelectSingleton.Destroy(gameObject);
        SceneManager.LoadScene(index);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
