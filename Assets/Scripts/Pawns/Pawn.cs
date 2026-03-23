using UnityEngine;

public abstract class Pawn : MonoBehaviour
{
    protected  Mover mover;

    public Controller controller;
    public Transform CamAnchor;

    public abstract void Move(Vector3 DirectionToMove);

    public abstract void Rotate(Vector3 DirectionToRotate);
    public abstract void Shoot();

    public float moveSpeed;
    public float turnSpeed;

    public Controller GetController() { return controller; }
    public virtual void Start()
    {
        //get the mover
        mover = GetComponent<Mover>();

    }
}
