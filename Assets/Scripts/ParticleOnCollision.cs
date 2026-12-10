using UnityEngine;

public class ParticleOnColliion : MonoBehaviour
{
    public GameObject particle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D() {
        Instantiate(particle,transform.position,transform.rotation);
        Destroy(gameObject);
    }
}
