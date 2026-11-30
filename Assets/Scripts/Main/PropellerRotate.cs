using UnityEngine;

public class PropellerRotate : MonoBehaviour
{
    [SerializeField]
    private float rotateSpeed = 0.5f;
     
    // Update is called once per frame
    void Update()
    {
         transform.Rotate(0, 0, rotateSpeed);
    }
}
