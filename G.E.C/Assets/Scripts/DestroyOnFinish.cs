using UnityEngine;

public class DestroyOnFinish : MonoBehaviour
{
    private ParticleSystem ps;

    void Update()
    {
        if (ps != null && !ps.IsAlive(true))
        {
            Destroy(gameObject);
        }
    }
}