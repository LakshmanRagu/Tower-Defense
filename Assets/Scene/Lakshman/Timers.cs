using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;

public class Timers : MonoBehaviour
{
    [SerializeField] float _min;
    [SerializeField] float _sec;

    [SerializeField] TMP_Text _txt;




    bool _running = true;

    public float Seconds
    {
        get { return _sec; }
        set { _sec = value; }
    }

    public float Minutes
    {
        get { return _min; }
        set { _min = value; }

    }



    // Start is called before the first frame update
    void Start()
    {

        StartCoroutine(Secon());
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private IEnumerator Secon()
    {
        while (_running)
        {

            yield return new WaitForSeconds(1f);


            Seconds++;


            if (Seconds > 59)
            {
                

                Minutes++;
                Seconds = 0;


                
               

            }
            


            _txt.text = $"{Minutes}:{Seconds:00}";
        }
    }
}