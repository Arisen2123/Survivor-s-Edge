using Unity.Mathematics;
using UnityEngine;

public class ChoiseHeroUIAnimationManager : MonoBehaviour
{
    public int AnimCounter = 0;
    public Animator anim;

    public void Position(int NextOrPrev)
    {
        if (NextOrPrev == 1)
            AnimCounter++;
        else
            AnimCounter--;

        if (AnimCounter == 4)
            AnimCounter = 0;
        if (AnimCounter == -1)
            AnimCounter = 3;
        anim.SetInteger("direction", AnimCounter);
        //int x = -1 % 4;
        //Debug.Log(x.ToString());
    }

    public void AnimCounterRest()
    {
        AnimCounter = 0;
    }

}
