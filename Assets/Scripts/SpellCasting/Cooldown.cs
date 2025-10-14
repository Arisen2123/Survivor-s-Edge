using UnityEngine;

[System.Serializable]
public class Cooldown
{
    [SerializeField] public float cooldownTime;
    private float _nextAvailableTime;
    
    public bool isOnCooldown =>  Time.time <= _nextAvailableTime;
    public void StartCooldown()
    {
        _nextAvailableTime = Time.time + cooldownTime;
    }

    public float RemainingCooldown()
    {
        if (_nextAvailableTime - Time.time >= 0) return _nextAvailableTime - Time.time;
        
        return 0;
    }
}
