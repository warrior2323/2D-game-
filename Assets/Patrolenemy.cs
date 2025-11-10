using UnityEngine;

public class Patrolenemy : MonoBehaviour
{
    public bool FacingLeft = true;
    public float movespeed = 2f;
    public Transform checkpoint;
    public float distance = 1f;

    public LayerMask layerMask;


    void Start()
    {

    }


    void Update()
    {
        transform.Translate(Vector2.left * Time.deltaTime);

        RaycastHit2D hit = Physics2D.Raycast(checkpoint.position, Vector2.down, distance, layerMask);

        if (hit == false && FacingLeft)
        {
            transform.eulerAngles = new Vector3(0, -180, 0);
            FacingLeft = false;
        }
        else if (hit == false && FacingLeft == false)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
            FacingLeft = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (checkpoint == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(checkpoint.position, Vector2.down * distance);

    }
}
