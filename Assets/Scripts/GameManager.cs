using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour

{
    public TextMeshProUGUI livesValueText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))//Cerrar juego
        {
            Application.Quit();
        }
        if (Input.GetKeyDown(KeyCode.R))//Reiniciar juego
        {
            SceneManager.LoadScene("Nivel1");
        }
    
    }
}
