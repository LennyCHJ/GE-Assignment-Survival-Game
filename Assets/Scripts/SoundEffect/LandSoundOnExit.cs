using UnityEngine;

public class LandSoundOnExit : StateMachineBehaviour
{
    public AudioClip landClip;
    [Range(0f, 1f)] public float landVolume = 1f;

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerMovements movement = animator.GetComponentInParent<PlayerMovements>();
        if (movement != null)
            movement.PlaySfx(landClip, landVolume);
    }
}