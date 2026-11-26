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

    public float force = 10;

    public float rotateSpeed = -5;



    // Update is called once per frame
    void Update()
    {



        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));


        if (Input.GetKeyDown(KeyCode.Space))
    {
            GameObject spawned = Instantiate(pociskRef, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawned.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(transform.up * force, ForceMode2D.Impulse);
    } 
            }
}
