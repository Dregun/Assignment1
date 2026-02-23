using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class GameScript : MonoBehaviour
{
    public GameObject pauseMenu;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseMenu.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }
}
