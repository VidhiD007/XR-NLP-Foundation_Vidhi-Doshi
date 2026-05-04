using System;
using UnityEngine;
using UnityEngine.XR;

public class XRPlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public XRNode moveStick = XRNode.LeftHand;
    public XRNode rotStick  = XRNode.RightHand;

    public Transform body;

    // [HideInInspector]
    public bool canMove = true;

    Rigidbody  _rigidbody;
    Transform  camTrans;
    bool       justClicked = false;
    int        rot         = 0;

    void Start()
    {
        camTrans  = Camera.main.transform;
        _rigidbody = GetComponent<Rigidbody>();
        body.position = new Vector3(camTrans.position.x, body.position.y, camTrans.position.z);
    }

    void Update()
    {
        if (!canMove)
        {
            _rigidbody.linearVelocity  = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            return;
        }

        var rotDevice = InputDevices.GetDeviceAtXRNode(rotStick);
        if (rotDevice.isValid)
        {
            rotDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 joyStick);
            if (!justClicked)
            {
                if (joyStick.x > .9f)
                {
                    rot += 90;
                    _rigidbody.MoveRotation(Quaternion.Euler(0, rot, 0));
                    justClicked = true;
                }
                else if (joyStick.x < -.9f)
                {
                    rot -= 90;
                    _rigidbody.MoveRotation(Quaternion.Euler(0, rot, 0));
                    justClicked = true;
                }
            }
            else if (Math.Abs(joyStick.x) < .1f)
            {
                justClicked = false;
            }
        }
    }

    void FixedUpdate()
    {
        if (!canMove)
        {
            _rigidbody.linearVelocity  = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            return;
        }

        var moveDevice = InputDevices.GetDeviceAtXRNode(moveStick);
        if (moveDevice.isValid)
        {
            moveDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 direction);

            if (direction.magnitude > 0.1f)
            {
                Vector3 moveDir = camTrans.forward * direction.y + camTrans.right * direction.x;
                moveDir.y = 0f;                          // flatten input direction
                moveDir   = moveDir.normalized * speed;

                // ── KEY FIX ──────────────────────────────────────────────
                // Don't overwrite Y — let the ramp collider push the player
                // up naturally. Only preserve existing Y (gravity/ramp push).
                _rigidbody.linearVelocity = new Vector3(
                    moveDir.x,
                    _rigidbody.linearVelocity.y,  // keep physics Y untouched
                    moveDir.z
                );
                // ─────────────────────────────────────────────────────────
            }
            else
            {
                // Stop horizontal movement only; keep Y for gravity/ramp
                _rigidbody.linearVelocity = new Vector3(
                    0,
                    _rigidbody.linearVelocity.y,
                    0
                );
            }
        }
    }
}