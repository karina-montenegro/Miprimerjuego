using UnityEngine;

public class Playermovement : MonoBehaviour
{
    private float _horizontalDirection;
    public float speed;
    public float jumpForce;
    public GameObject groundCheck;
    private Rigidbody2D _rigidbody2D;
    public LayerMask groundLayer;
    private bool _isGrounded;
    public float radius;
    public SpriteRenderer spriteRenderer;
    public Animator _animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();// obtiene la referencia al componente que tiene el objeto, en este caso: Rigidbody2D
    }

    // Update is called once per frame
    void Update()
    {
        _horizontalDirection = Input.GetAxisRaw("Horizontal");

        //Debug.Log(_horizontalDirection);

        if (_horizontalDirection != 0)
        {
            if (_horizontalDirection == -1)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipX = false;
            }
        }

        _rigidbody2D.linearVelocityX = _horizontalDirection * speed;
        _animator.SetFloat("movements", _rigidbody2D.linearVelocityX);

        if (Physics2D.OverlapCircle(groundCheck.transform.position, radius, groundLayer))
        {
            _isGrounded = true;
        }
        else
        {
            _isGrounded = false;
        }

        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && _isGrounded)
        {
            _rigidbody2D.AddForceY(jumpForce, ForceMode2D.Impulse);

        }
        _animator.SetBool("isJumping", !_isGrounded);
        _animator.SetBool("isWalking", Mathf.Abs(_rigidbody2D.linearVelocityX) > 0.1f && _isGrounded);
   
    }

   private void OnDrawGizmos()
    {
      Gizmos.DrawWireSphere(groundCheck.transform.position, radius);
    }
}
