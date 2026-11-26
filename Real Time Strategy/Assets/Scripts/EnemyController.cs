using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : Unit
{
    private Transform unit;
    private NavMeshAgent ai;
    private Animator anim;

    void Start()
    {
        ai = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        SetEnemy();
    }

    void SetEnemy()
    {
        Name = "Enemy";
        Health = 200;
        Damage = 100;
        Speed = 3.5f;
    }

    void Update()
    {
        if (MySelectable.allMySelectables.Count > 0)
        {
            if (unit != null && Vector3.Distance(transform.position, unit.position) < 15)
            {
                transform.LookAt(unit);
                if (Vector3.Distance(transform.position, unit.position) > 1.5f)
                    transform.position += transform.forward * Speed * Time.deltaTime;
                anim.SetFloat("Running", Speed);
            }
            else
                unit = MySelectable.allMySelectables[Random.Range(0, MySelectable.allMySelectables.Count)].transform;
        }
        if (unit == null) anim.SetFloat("Running", 0f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("Ally"))
        {
            anim.SetBool("Attack", true);
            StartCoroutine(Attack(other));
        }
    }

    IEnumerator Attack(Collider col)
    {
        var UnitClass = col.GetComponent<Unit>();
        while (col != null && UnitClass.Health > 0)
        {
            transform.LookAt(unit);
            UnitClass.Health -= Damage;
            yield return new WaitForSeconds(UnitController.delay * 3f);
        }
        anim.SetBool("Attack", false);
        if (col != null)
        {
            Destroy(col.gameObject, UnitController.delay);
            for (int i = 0; i < MySelectable.allMySelectables.Count; i++)
            {
                if (Vector3.Distance(transform.position, col.transform.position) < 5)
                {
                    MySelectable.allMySelectables.Remove(col.gameObject.GetComponent<MySelectable>());
                    MySelectable.currentlySelected.Remove(col.gameObject.GetComponent<MySelectable>());
                }
            }
        }
    }
}
