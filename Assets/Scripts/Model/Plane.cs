using UnityEngine;

public class Plane : Vehicles
{
    [SerializeField]
    private float rotateSpeed = 0.5f;
    private GameObject propeler;    

    protected override void Move()
    {
        // Вычисляем вектор движения вперед (куда направлен синий вектор локальной оси Z)
        Vector3 forwardVelocity = transform.forward * moveSpeed;

        // Сохраняем текущую скорость по вертикали (чтобы работала гравитация), но меняем X и Z
        rb.linearVelocity = new Vector3(forwardVelocity.x, rb.linearVelocity.y, forwardVelocity.z);  
    }

    protected override void TurnOn()
    {               
        if(propeler == null)
        {
            propeler = GameObject.Find("Propellor");
        }
        propeler.transform.Rotate(0, 0, rotateSpeed);
    }

    public override string GetData()
    {
        return base.GetData() + "Single-engine aircraft:\n" +
        "Crew and capacity: 1 pilot + up to 3 passengers\n" +
        "Engine power: ~160–240 hp\n" +
        "Cruising speed: ~200–255 km/h\n" +
        "Service ceiling: ~4,000–6,000 m\n" +
        "Maximum takeoff weight: ~1,100–1,450 kg\n";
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
