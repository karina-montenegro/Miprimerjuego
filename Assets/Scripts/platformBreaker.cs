using TMPro;
using UnityEngine;

public class platformBreaker : MonoBehaviour
{
    bool _breaking; //si es true significa que me estoy rompiendo.
    bool _restoring;//si es true significa que la plataforma se esta recuperando

    float _breakingTimer;
    float _restoringTimer;

    public float timeToBreak;
    public float timeToRestore;

    SpriteRenderer _spriteRenderer;
    BoxCollider2D _boxCollider;
    //test animacion
    Animator _animator; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider = GetComponent<BoxCollider2D>();
        //añadir animacion test
        _animator=GetComponent<Animator>();  
    }
    private void OnTriggerEnter2D(Collider2D other)//test agregar animacion luego de colision con player-plataforma
    {
        if(other.CompareTag("Player"))
        { 
            _animator.SetTrigger("StartDestroy");
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Playermovement player = collision.gameObject.GetComponent<Playermovement>();

        if (player != null ) {
            //significa que choque con el player y tengo que empezar a contarel tiempo y luego eliminarme.
            _breaking = true;
            _animator.SetTrigger("StartDestroy");//añadi esto
        } 
    }

    // Update is called once per frame
    private void Update()
    {
        if (_breaking)
        {
            _breakingTimer = _breakingTimer += Time.deltaTime;//añadi +
            
        }
        if (_restoring)
        {
            _restoringTimer = _restoringTimer += Time.deltaTime; 
        }
        if (_breakingTimer >= timeToBreak)
        {
            _spriteRenderer.enabled = false;
            _boxCollider.enabled = false;
            _restoring = true;
            _breaking = false;
            _breakingTimer = 0;
        }
        if (_restoringTimer >= timeToRestore)
        {
            _spriteRenderer.enabled = true;
            _boxCollider.enabled = true;
            _animator.SetTrigger("restore");//añadi esto
            _restoring = false;
            _restoringTimer = 0;
            _breaking = false;
            _breakingTimer = 0f;

        }

       // Debug.Log("BreakingTimer: " + _breakingTimer + "||| RestoringTimer. " + _restoringTimer);
        
    }
}
