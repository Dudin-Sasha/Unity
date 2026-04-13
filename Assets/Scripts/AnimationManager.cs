using UnityEngine;


public class AnimationManager : MonoBehaviour {
    private Animator animator;
    bool isMoving = false;

    private void Start() {
        animator = GetComponent<Animator>();
    }
    public void Update() {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        if (x != 0 || y !=0) isMoving = true;
        else isMoving = false;

        if (x > 0) {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        animator.SetFloat("MoveX", x);
        animator.SetFloat("MoveY", y);
        animator.SetBool("IsMoving", isMoving);

    }
}