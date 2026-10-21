using UnityEngine;

public class Sheath : MonoBehaviour
{
    private Animator anim;
	
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    
    void Update()
	{
		AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);

		if (Input.GetKeyDown(KeyCode.Alpha1) &&
			!state.IsName("Sheath") &&
			!anim.IsInTransition(0))
		{
			anim.SetTrigger("Sheath");
		}
	}
}