using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private GameObject LeftFlipper;
    [SerializeField] private GameObject RightFlipper;

    [SerializeField] private float FlipAngle;
    [SerializeField] private float StartAngle;
    [SerializeField] private float FlipSpeed;
    [SerializeField] private float ResetSpeed;
    private enum FlipperSide
    {
        left,
        right
    }
    private FlipperSide left;
    private FlipperSide right;

    private bool leftFlipperDown;
    private bool rightFlipperDown;
    private HingeJoint RightFlipperHinge;
    private HingeJoint LeftFlipperHinge;
    // Start is called before the first frame update
    void Awake()
    {
        //left = FlipperSide.left;
        //right = FlipperSide.right;
        RightFlipperHinge = RightFlipper.GetComponent<HingeJoint>();
        LeftFlipperHinge = LeftFlipper.GetComponent<HingeJoint>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            LeftFlipperHinge.useMotor = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            LeftFlipperHinge.useMotor = false;
        }
        if (Input.GetMouseButtonDown(1))
        {
            RightFlipperHinge.useMotor = true;

        }
        else if (Input.GetMouseButtonUp(1))
        {
            RightFlipperHinge.useMotor = false;
        }
    }
    /*
     * OLD SWINGING MOTION
    void SwingFlipper(FlipperSide Flipper) // To be used in FixedUpdate()
    {
        if (Flipper == FlipperSide.right)
        {
            
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 180-StartAngle+FlipAngle, 0));
            Quaternion currentRotation = FlipperRightHinge.transform.rotation;
            
            FlipperRightHinge.transform.rotation = Quaternion.RotateTowards(
                currentRotation,
                targetRotation,
                FlipSpeed * Time.deltaTime);
            if (currentRotation == targetRotation)
            {
                rightFlipperDown = false;
            }
        }
        if (Flipper == FlipperSide.left)
        {
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, StartAngle-FlipAngle, 0));
            Quaternion currentRotation = FlipperLeftHinge.transform.rotation;
            FlipperLeftHinge.transform.rotation = Quaternion.RotateTowards(
                currentRotation,
                targetRotation,
                FlipSpeed * Time.deltaTime);
            if (currentRotation == targetRotation)
            {
                leftFlipperDown = false;
            }
        }
    }
    private void ResetFlipper(FlipperSide Flipper)
    {
        if (Flipper == FlipperSide.right)
        {
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 180-StartAngle, 0));
            Quaternion currentRotation = FlipperRightHinge.transform.rotation;
            FlipperRightHinge.transform.rotation = Quaternion.RotateTowards(
                currentRotation,
                targetRotation,
                ResetSpeed * Time.deltaTime
                );
        }
        if (Flipper == FlipperSide.left)
        {
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0, StartAngle, 0));
            Quaternion currentRotation = FlipperLeftHinge.transform.rotation;
            FlipperLeftHinge.transform.rotation = Quaternion.RotateTowards(
                currentRotation,
                targetRotation,
                ResetSpeed * Time.deltaTime
                );
        }
    }
    private void FixedUpdate()
    {
        if (rightFlipperDown == true)
        {
            Debug.Log("Flipper Right Down");
            SwingFlipper(FlipperSide.right);
        } 
        else if (rightFlipperDown == false)
        {
            ResetFlipper(FlipperSide.right);
        }
        if (leftFlipperDown == true)
        {
            Debug.Log($"Flipper Left Down");
            SwingFlipper(FlipperSide.left);
        }
        else if (leftFlipperDown == false)
        {
            ResetFlipper(FlipperSide.left);
        }
        
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, FlipAngle, 0));
        // Constantly move the rotation to
        FlipperRight.transform.rotation = Quaternion.RotateTowards(
            FlipperRight.transform.rotation,
            targetRotation,
            50*Time.deltaTime);
        targetRotation = Quaternion.Euler(new Vector3(0, -FlipAngle, 0));
        // Constantly move the rotation to
        FlipperLeft.transform.rotation = Quaternion.RotateTowards(
            FlipperLeft.transform.rotation,
            targetRotation,
            50*Time.deltaTime);
        
        


    } */

}
