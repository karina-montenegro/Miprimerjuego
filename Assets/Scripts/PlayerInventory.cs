using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerInventory : MonoBehaviour
{
    public int coins;
    public TextMeshProUGUI coinsValueText;
    public int quantityCoin = 10;
    public GameObject End; // referencia al texto 
    //test
    public Animator _endAnimator;
    public void AddCoins(int quantity)
    {
        coins = coins + quantity;
        coinsValueText.text = coins.ToString();

    }
    public void RemoveCoins(int quantity)
    {
        coins -= quantity;
    }

    public void updateText()
    {
        coinsValueText.text = coins.ToString();

    }
    private void Start()
    {//añadir animacion test
        _endAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    { 
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null && inventory.coins >= quantityCoin)
            {
                inventory.RemoveCoins(quantityCoin);//restar monedas
                inventory.updateText();
                End.SetActive(true);

                if (_endAnimator != null)
                {
                    _endAnimator.Play("tree");
                    
                }
                StartCoroutine(MostrarYDesactivarFinal());
                IEnumerator MostrarYDesactivarFinal()
                {
                    End.SetActive(true);//mostrar texto u objeto final
                    yield return new WaitForSeconds(3f);//esperar 3 segundos
                    End.SetActive(false);//ocultar despues
                }
                IEnumerator DesactivarAnimation()
                {
                   yield return new WaitForSeconds(10f);//esperar 10 segundos
                    _endAnimator.enabled = false;//ocultar despues
                }
            }
        }
    }

}
