using UnityEngine;

public class Coin : MonoBehaviour
{
    public int quantity;
    //test animacion
    Animator _animator;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerInventory playerInventory = collision.gameObject.GetComponent<PlayerInventory>();

        if(playerInventory != null)
            
        {
            //Añadir 1 coin
            playerInventory.AddCoins(quantity);

            Destroy(gameObject);
        }
    }

}
