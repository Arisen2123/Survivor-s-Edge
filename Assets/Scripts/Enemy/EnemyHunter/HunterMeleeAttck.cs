using System;
using UnityEngine;

public class HunterMeleeAttck : MonoBehaviour
{
    public Animator Anim;
    private BoxCollider2D box;
    public SpriteRenderer AttackVisual;
    public int baseDamage = 10;
    public AttackStats.AttackEffectType effects;
    public AttackStats.DamageType DamageTypeScale;

    private void Start()
    {
        box = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        boxColliderPosition();
    }

    private void boxColliderPosition()
    {
        //Right
        if (Anim.GetFloat("AttackHorizontal") > 0)
        {
            box.size = new Vector2(0.55f, 0.85f);
            box.offset = new Vector2(0.55f, 0f);
            AttackVisual.transform.position = new Vector3(0.55f, 0, 0) + transform.position;
            AttackVisual.transform.eulerAngles = new Vector3(0, 0, 0f);
            AttackVisual.transform.localScale = new Vector3(1, 1, 1);
        }
        //left
        else if (Anim.GetFloat("AttackHorizontal") < 0)
        {
            box.size = new Vector2(0.55f, 0.85f);
            box.offset = new Vector2(-0.55f, 0f);
            AttackVisual.transform.position = new Vector3(-0.55f, 0, 0) + transform.position;
            AttackVisual.transform.eulerAngles = new Vector3(0, 0, 0f);
            AttackVisual.transform.localScale = new Vector3(-1, 1, 1);
        }
        //Up
        else if (Anim.GetFloat("AttackVertical") > 0)
        {
            box.size = new Vector2(0.85f, 0.55f);
            box.offset = new Vector2(0f, 0.55f);
            AttackVisual.transform.position = new Vector3(0, 0.55f, 0) + transform.position;
            AttackVisual.transform.eulerAngles = new Vector3(0, 0, 90f);
            AttackVisual.transform.localScale = new Vector3(1, 1, 1);
        }
        //down
        else if (Anim.GetFloat("AttackVertical") < 0)
        {
            box.size = new Vector2(0.85f, 0.55f);
            box.offset = new Vector2(0f, -0.55f);
            AttackVisual.transform.position = new Vector3(0, -0.55f, 0) + transform.position;
            AttackVisual.transform.eulerAngles = new Vector3(0, 0, 270f);
            AttackVisual.transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>() != null)
        {
            var player = other.gameObject.GetComponent<PlayerDamageFacade>();
            if (player == null) return;
            
            player.ApplyHit(HunterEnemyAttack());
        }
    }
    
    public AttackStats.AttackData HunterEnemyAttack()
    {
        return new AttackStats.AttackData()
        {
            damage = baseDamage,
            effects = effects,
            DamageTypeScale = DamageTypeScale
        };
    }
}
