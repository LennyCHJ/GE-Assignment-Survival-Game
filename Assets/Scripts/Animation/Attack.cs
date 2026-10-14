using UnityEngine;

public class Attack : MonoBehaviour
{
    private Animator anim;
	
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
		{
			anim.SetTrigger("Attack");
		}
    }
}