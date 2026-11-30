using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KocakLogic : MonoBehaviour
{
     [Range (1,20)] int sajt = 8;
    public string kisKacsa = "Cica";
    [SerializeField] bool canJump = false;
    [SerializeField] private byte mezokovesd = 5;

    [SerializeField] KeyCode jumpKey = KeyCode.Space;

    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(jumpKey) && canJump)
        {
            canJump = false;
            rb.velocity = Vector3.zero;
            rb.AddForce(0, 500, 0);
        }
    }
    private void OnCollisionEnter(Collision col)
    {
        switch(col.gameObject.tag)
        {
            case "Ground":
                canJump = true; 
                break;
        }
    }
}
