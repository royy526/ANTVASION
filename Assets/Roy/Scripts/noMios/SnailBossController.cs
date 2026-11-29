using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SnailBossController : MonoBehaviour
{
    GameObject Player;
    Rigidbody2D RigidBody;
    private bool _isDead = false;
    private bool _isCoolDownAttack = false;
    public float CoolDown;
    public float _health = 25f;
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        RigidBody = GetComponent<Rigidbody2D>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Attack();
        }
    }
    void Attack()
    {
        GameController.DamagePlayer(1, Player);
        StartCoroutine(Cooldown());
    }

    private IEnumerator Cooldown()
    {
        _isCoolDownAttack = true;
        yield return new WaitForSeconds(CoolDown);
        _isCoolDownAttack = false;
    }

    public void Death()
    {
        Destroy(gameObject);
    }

    public void ReceivedDamage(Collider2D Collition)
    {


        if (Collition.gameObject.CompareTag("bullet") || Collition.gameObject.CompareTag("Melee"))
        {
            _health -= 1;
            if (_health == 0) { Death(); }
        }
    }
    private void OnTriggerEnter2D(Collider2D Collition)
    {
        ReceivedDamage(Collition);
    }
}
