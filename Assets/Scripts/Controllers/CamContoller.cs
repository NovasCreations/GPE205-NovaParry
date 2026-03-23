using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Reference to the player GameObject.

    public Pawn pawn;

    // The distance between the camera and the player.
    private Vector3 offset;

    public Vector3 rotationAngles;

    //the rotation smoothing speed
    public float rotationSpeed = 5f;
    public float downwardAngle = 20f;

    

    // Start is called before the first frame update.
    public void StartCamera(Pawn targetPawn)
    {
        pawn = targetPawn;
        
        Transform CamAnchor = pawn.CamAnchor;
       
    }

    // LateUpdate is called once per frame after all Update functions have been completed.
    void LateUpdate()
    {
        // Maintain the same offset between the camera and player throughout the game.
        transform.position = pawn.CamAnchor.position + offset;
        // calculate the target rotation based on the pawns forward direction
        Quaternion targetRotation = Quaternion.Euler(downwardAngle, pawn.CamAnchor.transform.eulerAngles.y, 0f);
        //smoothly intrepolate the cameras postition to alighn behind the pawn
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        transform.rotation = targetRotation;
    }
}