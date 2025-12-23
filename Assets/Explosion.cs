using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float destroyTime = 0.6f;

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }
}
