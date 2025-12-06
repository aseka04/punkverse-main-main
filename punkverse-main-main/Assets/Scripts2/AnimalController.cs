using UnityEngine;

public class AnimalController : MonoBehaviour
{
    public Animator anim;
    public float moveSpeed;

    void Update()
    {
        float vertical = Input.GetAxis("Vertical");
        moveSpeed = Mathf.Abs(vertical);

        anim.SetFloat("speed", moveSpeed);
    }
}
