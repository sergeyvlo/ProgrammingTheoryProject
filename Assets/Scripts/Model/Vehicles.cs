using UnityEngine;
using UnityEngine.Rendering.UnifiedRayTracing;

// INHERITANCE
public abstract class Vehicles : MonoBehaviour
{
    public float moveSpeed = 0f;
    public float maxSpeed = 0;
    public float acceleration = 1;

    protected Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual string GetData()
    {
        return "Average technical data ";
    }

    protected abstract void Move();

    protected abstract void TurnOn();
}
