using UnityEngine;

public class moverTank : Mover
{
    
    private Rigidbody rb;
    public void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    public override void Move(Vector2 moveDirection, float moveSpeed)
    {
        Vector3 moveVector = new Vector3(moveDirection.x, 0, moveDirection.y);
        moveVector = transform.TransformDirection(moveVector);

        rb.MovePosition(rb.position+( moveVector *(moveSpeed * Time.deltaTime)));
    }

    public override void Rotate(Vector2 rotateDirection,float turnSpeed)
    {
        transform.Rotate(0, rotateDirection.x * (turnSpeed *Time.deltaTime), 0);
    }

}
