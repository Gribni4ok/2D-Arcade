using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    [SerializeField] private float time;
    private float destroyTimer;
    void Start()
    {
        destroyTimer = time;   
    }
    void Update()
    {
        destroyTimer -= Time.deltaTime;
        if(destroyTimer <= 0 ) Destroy(gameObject);
    }
}
