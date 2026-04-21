using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gluegone : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(TeleportDelay());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator TeleportDelay()
    {
        //Like setting it true then makes it freeze the action
        
        //Disables the tp for like a 3.5s
        yield return new WaitForSeconds(10f);

        Destroy(gameObject);
        //Teleport u to locale


        
    }
}



