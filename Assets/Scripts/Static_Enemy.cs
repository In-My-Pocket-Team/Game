using UnityEngine;
using UnityEngine.SceneManagement;

public class Static_Enemy : MonoBehaviour
{
    [SerializeField] private Animator anim;

    private void Start()
    {
        anim.Play("Look Left");
    }
}
