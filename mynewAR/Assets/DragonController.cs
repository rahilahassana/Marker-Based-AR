using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonController : MonoBehaviour
{
    [SerializeField] private float speed;
    private FixedJoystick fixedjoystick;
    private Rigidbody rigitBody;

    private void OnEnable()
    {
        fixedjoystick = FindObjectOfType<FixedJoystick>();
        rigitBody = gameObject.GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        float xval = fixedjoystick.Horizontal;
        float yval = fixedjoystick.Vertical;
        Vector3 movenment = new Vector3(xval, 0, yval);
        rigitBody.velocity = movenment;
        if (xval != 0 && yval != 0)
        {
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, Mathf.Atan2(xval, yval) * Mathf.Rad2Deg, transform.eulerAngles.z);
        }
    }
}
