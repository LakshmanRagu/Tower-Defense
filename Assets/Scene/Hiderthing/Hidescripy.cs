using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hidescripy : MonoBehaviour
{

    string _tagStore;
    
        
            
        
    
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Armour"))
        {
            _tagStore = other.tag;

			other.tag= "Invisible";
			
			var sc = other.GetComponent<SpriteRenderer>();
			var c = sc.color;
			c.a = 0f;
			sc.color = c;
            
			
			var parent = other.transform;
			for (int i = 0; i < parent.childCount; i++)
			{
				var child = parent.GetChild(i);
				var PrevPos = child.localPosition;
				child.localPosition = new Vector3(PrevPos.x, PrevPos.y, 9);
			}
        }

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Invisible"))
        {
			other.tag= _tagStore;
			var sc = other.GetComponent<SpriteRenderer>();
			var c = sc.color;
			c.a = 1f;
			sc.color = c;
            
			
			var parent = other.transform;
			for (int i = 0; i < parent.childCount; i++)
			{
				var child = parent.GetChild(i);
				var PrevPos = child.localPosition;
				child.localPosition = new Vector3(PrevPos.x, PrevPos.y, 0);

			}
        }


    }
}
