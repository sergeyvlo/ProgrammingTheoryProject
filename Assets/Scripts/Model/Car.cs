using System;
using UnityEngine;

// INHERITANCE
public class Car : Vehicles
{
    public ParticleSystem smokeParticle;

    // POLYMORPHISM
    protected override void Move()
    {
        if (moveSpeed < maxSpeed)
        {
            moveSpeed += acceleration * Time.fixedDeltaTime;
            moveSpeed = Mathf.Min(moveSpeed, maxSpeed);
        }

        // Вычисляем вектор движения вперед (куда направлен синий вектор локальной оси Z)
        Vector3 forwardVelocity = transform.forward * moveSpeed;

        // Сохраняем текущую скорость по вертикали (чтобы работала гравитация), но меняем X и Z
        rb.linearVelocity = new Vector3(forwardVelocity.x, rb.linearVelocity.y, forwardVelocity.z);
    }

    // POLYMORPHISM
    protected override void TurnOn()
    {
        if (!smokeParticle.isPlaying)
        {
            smokeParticle.Play();
        }
    }

    // POLYMORPHISM
    public override string GetData()
    {
        return base.GetData() + "Сargo minivan:\n" +
        "Load capacity: 600–850 kg\n" +
        "Cargo compartment volume: 3.0–4.5 m³\n" +
        "Engine: 1.5–1.6 l (90–115 hp)\n" +
        "Fuel consumption: 7–9 l/100 km;\n";
    }

    // Update is called once per frame
    void Update()
    {
        if (MainManager.Instance.IsTurnOn)
        {
            TurnOn();
        }

        if (MainManager.Instance.IsMove)
        {
            Move();
        }
    }
}
