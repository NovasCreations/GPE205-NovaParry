using UnityEngine;

public class PawnTank : Pawn
{
    public float shootForce;
    private Shooter shooterTank;
    public override void Start()
    {
        //save my tank in my game manager
        GameManager.instance.tanks.Add(this);
        //get shooter component
        shooterTank = GetComponent<tankShooter>();
        //do what all pawns do
        base.Start();
    }

    public void OnDestroy()
    {
        GameManager.instance.tanks.Remove(this);
       
    }
    public override void Move(Vector3 DirectionToMove)
    {
        //tell mover to move
        mover.Move(DirectionToMove,moveSpeed);
    }

    public override void Rotate(Vector3 DirectionToRotate)
    {
        //tell mover to rotate
        mover.Rotate(DirectionToRotate,turnSpeed);
    }

    public override void Shoot()
    {
        shooterTank.Shoot();
        Debug.Log("Shots Fired");
    }

    
}
