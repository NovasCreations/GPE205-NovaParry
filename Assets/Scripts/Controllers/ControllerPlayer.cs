using UnityEngine;
using UnityEngine.InputSystem;
public class ControllerPlayer : Controller
{
    public InputActionAsset InputActions;
    public override void MakeDecisions()
    {
        //read value of input action asset
        Vector2 movementVector = InputActions["Move"].ReadValue<Vector2>();
        pawn.Move(new Vector2(0, movementVector.y));
        pawn.Rotate(new Vector2(movementVector.x, 0));

        if (InputActions["Shoot"].triggered)
        {
            pawn.Shoot();
        }
    }
    private void Start()
    {
        // Enable input actions
        InputActions.Enable();

        //add this to players
        GameManager.instance.players.Add(this);
    }

    public void OnDestroy()
    {
        //remove this from the list
        GameManager.instance.players.Remove(this);
    }

}
