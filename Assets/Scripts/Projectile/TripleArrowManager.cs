using UnityEngine;

public class TripleArrowManager : MonoBehaviour
{
    public ArrowProjectile direction;
    public GameObject midArrow;
    [SerializeField] private GameObject[] ExtraArrows;
    void OnEnable()
    {
        ExtraArrows[GetExtrasArrow()].GetComponent<TrippleArrowProjectile>().ThisArrowActive(direction.direction, midArrow, -20f);
        ExtraArrows[GetExtrasArrow()].GetComponent<TrippleArrowProjectile>().ThisArrowActive(direction.direction, midArrow, 20f);
    }
    
    private int GetExtrasArrow()
    {
        for (int i = 0; i < ExtraArrows.Length; i++)
        {
            if (!ExtraArrows[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
