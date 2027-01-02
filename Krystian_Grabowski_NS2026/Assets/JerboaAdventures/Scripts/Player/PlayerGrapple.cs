using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DistanceJoint2D), typeof(LineRenderer))]

public class PlayerGrapple : MonoBehaviour
{
    private DistanceJoint2D joint;
    private Vector2 direction;
    [SerializeField]private float maxLenght;
    [SerializeField]private LayerMask grappleLayers;
    private LineRenderer line;
    public bool isAttached => joint.enabled;
    private bool hasScarf;

    private void Awake()
    {
        joint = GetComponent<DistanceJoint2D>();
        joint.enabled = false;
        line = GetComponent<LineRenderer>();
        line.enabled = false;
    }

    private void Update() => TryGrapple();
    private void LateUpdate()
    {
        line.enabled = joint.enabled;
        if(line.enabled == true)
        {
            line.SetPosition(0, transform.position);
            line.SetPosition(1, joint.connectedAnchor);
        }
    }

    private void TryGrapple()
    {
        if (hasScarf == true && Input.GetKeyDown(KeyCode.E))
        {
            if(joint.enabled == true)
            {
                Detach();
                return;
            }
            Vector3 mouse = Input.mousePosition;
            mouse.z = Mathf.Abs(Camera.main.transform.position.z);
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(mouse);
            direction = (mousePos - (Vector2)transform.position).normalized;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, maxLenght, grappleLayers);
            if(hit.collider != null)
            {
                joint.connectedAnchor = hit.point;
                joint.distance = Vector2.Distance(transform.position, hit.point);
                joint.enabled = true;
            }
        }
    }

    public void Detach() => joint.enabled = false;

    public void ScarfEnable() => hasScarf = true;
    public void ScarfDisable()
    {
        hasScarf = false;
        Detach();
    }
}
