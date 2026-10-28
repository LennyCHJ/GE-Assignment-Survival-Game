using UnityEngine;

public class Block : MonoBehaviour
{
    private Animator anim;
	
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    
    void Update()
	{
		anim.SetBool("Blocking", Input.GetMouseButton(1));
	}
}