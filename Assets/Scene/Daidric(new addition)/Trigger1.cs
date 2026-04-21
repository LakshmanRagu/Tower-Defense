using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger1 : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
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
				child.localPosition = new Vector3(PrevPos.x, PrevPos.y, -9);
			}
        }

    }
	
}
