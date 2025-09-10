using UnityEngine;

public class PlatformInMovement : MonoBehaviour
{
    public GameObject ObjectToMove;//objeto a mover

    public Transform StartPoint;
    public Transform EndPoint;

    public float speed;
    private Vector3 MoveTowars; //mover hacia
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveTowars= EndPoint.position; 
    }

    // Update is called once per frame
    void Update()
    {
       ObjectToMove.transform.position= Vector3.MoveTowards(ObjectToMove.transform.position, MoveTowars, speed* Time.deltaTime);  
        
        if(ObjectToMove.transform.position == EndPoint.position)
        {
            MoveTowars = StartPoint.position;
        }
        if (ObjectToMove.transform.position == StartPoint.position)
        {
            MoveTowars = EndPoint.position;
        }
    }
}
