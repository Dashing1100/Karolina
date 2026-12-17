using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class TongueGrapple : MonoBehaviour
{
    [SerializeField] private float grappleLength;
    [SerializeField] private LayerMask grappleLayer;
    [SerializeField] private LineRenderer tongue;

    private static readonly int bleh = Animator.StringToHash("Bleh");

    private Vector3 grapplePoint;
    private DistanceJoint2D joint;
    private Animator animator;
    private Rigidbody2D rb;
    private CinemachineCamera cinemachine;
    private Quaternion hitpoint;
    private bool rotReached = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        cinemachine = GetComponentInChildren<CinemachineCamera>();
    }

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

            float atan = Mathf.Atan2(grapplePoint.y - transform.position.y, grapplePoint.x - transform.position.x);

            if (rotReached == false)
            {
                gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, Quaternion.Euler(0, 0, atan * Mathf.Rad2Deg - 90), Time.deltaTime * 6f);
                cinemachine.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, Quaternion.Euler(0, 0, atan * Mathf.Rad2Deg - 90), Time.deltaTime * 12f);
                if (gameObject.transform.rotation == Quaternion.Euler(0, 0, atan * Mathf.Rad2Deg - 90))
                {
                    rotReached = true;
                }
            }
            else if (rotReached == true)
            {
                gameObject.transform.rotation = Quaternion.Euler(0, 0, atan * Mathf.Rad2Deg - 90);
                cinemachine.transform.rotation = Quaternion.Euler(0, 0, atan * Mathf.Rad2Deg - 90);
            }
        }
        else if (tongue.enabled == false)
        {
            gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, Quaternion.Euler(0, 0, 0), Time.deltaTime * 4f);
            cinemachine.transform.rotation = Quaternion.Lerp(cinemachine.transform.rotation, Quaternion.Euler(0, 0, 0), Time.deltaTime * 4f);
            rotReached = false;
        }
        animator.SetBool(bleh, tongue.enabled);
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

            float distance = Vector2.Distance(transform.position, hit.point);
            distance = Mathf.Clamp(distance, 0, grappleLength);
            hitpoint = Quaternion.Euler(grapplePoint);

            if (hit.collider != null)
            {
                grapplePoint = hit.point;
                
                joint.connectedAnchor = grapplePoint;
                joint.enabled = true;
                joint.distance = distance;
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