using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int lives = 1; //comienza con una vida
    public Image heart; // arrastrar la imagen desde el inspector
    public Animator animator;//arrastrar en inspector
    private bool isDead = false;

    //hacer daño al jugador
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            DamagePlayer(1);
        }
    }

    public void DamagePlayer(int damage)
    {
        lives = lives - damage;
        // Debug.Log("Player lives: " + lives);

        //Reiniciar
        if (lives <= 0)
        {
            SceneManager.LoadScene("Nivel1");
        }
        // si tienes 0 vidas apagar corazon
        if (lives <= 0 && heart != null)
        {
            heart.color = new Color(0.3f, 0.3f, 0.3f, 1f);//gris oscuro
        }
    }
   
}
