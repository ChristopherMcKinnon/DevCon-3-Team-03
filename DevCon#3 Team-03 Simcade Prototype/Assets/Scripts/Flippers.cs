using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private GameObject FlipperLeft;
    [SerializeField] private GameObject FlipperRight;
    [SerializeField] private Rigidbody FlipperLeftRB;
    [SerializeField] private Rigidbody FlipperRightRB;

    [SerializeField] private float FlipAngle;
    private enum FlipperSide
    {
        left,
        right
    }
    private FlipperSide left;
    private FlipperSide right;
    // Start is called before the first frame update
    void Start()
    {
        left = FlipperSide.left;
        right = FlipperSide.right;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            SwingFlipper(left);
        }
        if (Input.GetMouseButtonDown(1))
        {

            SwingFlipper(right);
        }
    }
    void SwingFlipper(FlipperSide Flipper)
    {
        // GetComponent<Rigidbody2D>().AddTorque(360, ForceMode2D.Impulse);
        if (Flipper == FlipperSide.left && FlipperLeft.transform.eulerAngles.y > -100) // Use a flip buffer instead later
        {
            FlipperLeftRB.AddTorque(new Vector3(0, -1000, 0), ForceMode.Force);
        }
        if (Flipper == FlipperSide.right && FlipperRight.transform.eulerAngles.y < 100) // Use a flip buffer instead later
        {
            FlipperRightRB.AddTorque(new Vector3(0, 1000, 0), ForceMode.Force);
        }
    }
    private void FixedUpdate()
    {

        /*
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
        
        */
        if (FlipperRight.transform.eulerAngles.y > 120)
        {
            FlipperRight.transform.eulerAngles = new Vector3(0, FlipAngle, 0);
            FlipperRightRB.angularVelocity = new Vector3(0, 0, 0);
        }
        if (FlipperLeft.transform.eulerAngles.y < 240)
        {
            Debug.Log("hi");
            FlipperLeft.transform.eulerAngles = new Vector3(0, -FlipAngle, 0);
            FlipperLeftRB.angularVelocity = new Vector3(0, 0, 0);
        }
        
    }
}
