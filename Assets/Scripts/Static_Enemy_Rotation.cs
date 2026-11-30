using System.Collections;
using UnityEngine;

public class Static_Enemy_Rotation : MonoBehaviour
{
    [SerializeField] private Transform enemy;

    [SerializeField] private Transform Left;
    [SerializeField] private Transform Right;

    private bool can_rotate = true;

    private string look_direction = "left";

    private float turn_speed = 500f;

    private Vector3 rotation;

    private void Start()
    {
        rotation = new Vector3(transform.rotation.x, -90f, transform.rotation.z);
    }

    private void Update()
    {
        if (can_rotate)
        {
            if(look_direction == "left")
            {
                StartCoroutine(LookDirection(Left));
            }
            else if(look_direction == "right")
            {
                StartCoroutine(LookDirection(Right));
            }
        }
    }

    public string LookLeft()
    {
        look_direction = "left";
        return look_direction;
    }

    public string LookRight()
    {
        look_direction = "right";
        return look_direction;
    }

    private IEnumerator LookDirection(Transform look_transform)
    {
        //Vector3 target_direction = look_transform.transform.position - transform.position;

        // Turn towards the point
        //Quaternion target_rotation = Quaternion.LookRotation(target_direction);
        //transform.rotation = Quaternion.RotateTowards(transform.rotation, target_rotation, turn_speed * Time.deltaTime);
        
        new WaitForSeconds(5f);
        can_rotate = false;
        if(look_direction == "left")
        {
            look_direction = "right";
        }
        else
        {
            look_direction = "left";
        }
        yield return new WaitForSeconds(3f);
        can_rotate = true;
    }
}
