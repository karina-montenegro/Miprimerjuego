using Unity.VisualScripting;
using UnityEngine;

public class FallingTrap : MonoBehaviour
{
    public Transform spawnPoint;// arrastrar aqui el objeto
    public float resetDelay =2f;//tiempo antes de aparecer

    private Vector3 originalPosition;
    private Rigidbody2D rb;
    private Collider2D coll;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();    
        coll = GetComponent<Collider2D>();
        originalPosition = spawnPoint.position;  
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //detectar piso por layer
        if(collision.gameObject.layer == LayerMask.NameToLayer("Grounded"))
        {
                //desactiva para que no se vea ni colisione
                gameObject.SetActive(false);    
                Invoke("ResetTrap",resetDelay);
        }
        void ResetTrap()
        {
            //restablece posicion arriba y reactiva
            transform.position = originalPosition;
            rb.linearVelocity=Vector2.zero;  //detiene movimiento anterior
            gameObject.SetActive(true);
        }

        
    }
}
