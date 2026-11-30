using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TongueGrapple : MonoBehaviour
{
    [SerializeField] private float grappleLength;
    [SerializeField] private LayerMask grappleLayer;
    [SerializeField] private LineRenderer tongue;

    private Vector3 grapplePoint;
    private DistanceJoint2D joint;

    void Start()
    {
        joint = gameObject.GetComponent<DistanceJoint2D>();
        joint.enabled = false;
        tongue.enabled = false;
    }

    void Update()
    {
        if (tongue.enabled == true)
        {
            tongue.SetPosition(0, grapplePoint);
            tongue.SetPosition(1, transform.position);
        }
    }

    public void Grapple(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            RaycastHit2D hit = Physics2D.Raycast(
            origin: Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()),
            direction: Vector2.zero,
            distance: Mathf.Infinity,
            layerMask: grappleLayer);

            if (hit.collider != null)
            {
                grapplePoint = hit.point;
                grapplePoint.z = 0;
                joint.connectedAnchor = grapplePoint;
                joint.enabled = true;
                joint.distance = grappleLength;
                tongue.enabled = true;
            }
        }
        else if (ctx.canceled)
        {
            joint.enabled = false;
            tongue.enabled = false;
        }
    }
}