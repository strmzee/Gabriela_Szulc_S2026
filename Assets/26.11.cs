using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Armata : MonoBehaviour
{
public GameObject pociskRef;
public Transform shootPoint;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    public float speed = 10;

    public float rotateSpeed = 90;


    public float maxForce = 10;
    private float force;
    public float deltaForce = 5;


    //Feedback
    public Transform feedback;


    // Update is called once per frame
    void Update()
    {


        if(Input.GetKey(KeyCode.Space) && force < maxForce)
        {
            force += Time.deltaTime * deltaForce;

        }


        transform.Rotate(0, 0, -rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));

        //strzelanie
        if (Input.GetKeyUp(KeyCode.Space))
        {
            GameObject spawned = Instantiate(pociskRef, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawned.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(transform.up * speed * force, ForceMode2D.Impulse);

            force = 0;
        }


        feedback.localScale = new Vector3(force / maxForce, feedback.localScale.y, feedback.localScale.z);
    }
}
