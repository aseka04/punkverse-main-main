using UnityEngine;

using UnityEngine.AI;

public class AnimalAi : MonoBehaviour
{
    public Animator anim;
    public NavMeshAgent agent;

    void Update()
    {
        anim.SetFloat("speed", agent.velocity.magnitude);
    }
}

