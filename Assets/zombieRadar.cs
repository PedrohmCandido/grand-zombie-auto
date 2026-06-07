using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zombieRadar : MonoBehaviour
{
    private Transform target;
    public float _range;
    public float speed;
    public float rotationSpeed;
    private Animator zombieAnim;

    void Start()
    {
        zombieAnim = GetComponent<Animator>();
    }

    void Update()
    {
        if (target != null)
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0;

            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    rotationSpeed * Time.deltaTime
                );
            }

            float dist = Vector3.Distance(target.position, transform.position);
            if (dist <= _range)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    target.position,
                    speed * Time.deltaTime
                );
                zombieAnim.SetBool("runZombie", true);
                zombieAnim.SetBool("idleZombie", false);
            }
        }
        else
        {
            zombieAnim.SetBool("runZombie", false);
            zombieAnim.SetBool("idleZombie", true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Personagem"))
        {
            target = other.transform.root;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Personagem"))
        {
            target = null;
        }
    }
}