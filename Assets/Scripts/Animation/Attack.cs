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
		AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);

		if (Input.GetMouseButtonDown(0) &&
			!state.IsName("Attack") &&
			!anim.IsInTransition(0))
		{
			anim.SetTrigger("Attack");
		}
	}
}