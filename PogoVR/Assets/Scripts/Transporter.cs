using UnityEngine;

public class Transporter : MonoBehaviour
{
    public Transform pogo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(pogo.position.x, pogo.position.y + 1, pogo.position.z);
    }
}
