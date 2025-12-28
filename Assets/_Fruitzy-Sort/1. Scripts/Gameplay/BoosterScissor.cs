using DG.Tweening;
using UnityEngine;

public class BoosterScissor : MonoBehaviour
{
    [SerializeField] private Animation anim;
    [SerializeField] private AnimationClip actionAnim, finishAnim;
    public void OnAction(Vector3 pos)
    {
        transform.position = pos;
        anim.Play(actionAnim.name);
        DOVirtual.DelayedCall(actionAnim.length, OnFinish);
        SoundManager.Instance.PlayFX(ESound.ScissorSound);
    }

    private void OnFinish()
    {
        anim.Play(finishAnim.name);
    }
    
    
}
