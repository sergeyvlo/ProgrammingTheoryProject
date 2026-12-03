using UnityEngine;

// INHERITANCE
public class Plane : Vehicles
{
    [SerializeField]
    private float rotateSpeed = 0.5f;
    private GameObject propeler;

    [SerializeField] private float liftForce = 5f;       // Скорость набора высоты
    [SerializeField] private float pitchSpeed = 15f;     // Скорость наклона носа вверх
    [SerializeField] private float maxPitchAngle = 20f;  // Максимальный угол наклона при взлете   

    // POLYMORPHISM
    protected override void Move()
    {
        if (moveSpeed < maxSpeed)
        {
            moveSpeed += acceleration * Time.fixedDeltaTime;
            moveSpeed = Mathf.Min(moveSpeed, maxSpeed);
        }

        // 2. Вычисляем движение вперед
        Vector3 forwardVelocity = transform.forward * moveSpeed;
        float verticalVelocity = rb.linearVelocity.y;

        // 3. Проверяем, достигли ли мы взлетной скорости
        if (moveSpeed >= maxSpeed)
        {
            // Плавно меняем вертикальную скорость, чтобы преодолеть гравитацию
            verticalVelocity = Mathf.Lerp(verticalVelocity, liftForce, Time.fixedDeltaTime * 2f);

            // Задираем нос самолета вверх (в Unity отрицательный угол по X поднимает нос)
            Quaternion targetRotation = Quaternion.Euler(-maxPitchAngle, transform.eulerAngles.y, transform.eulerAngles.z);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, pitchSpeed * Time.fixedDeltaTime);
        }

        // 4. Применяем итоговую скорость
        rb.linearVelocity = new Vector3(forwardVelocity.x, verticalVelocity, forwardVelocity.z);
    }

    // POLYMORPHISM
    protected override void TurnOn()
    {
        if (propeler == null)
        {
            propeler = GameObject.Find("Propellor");
        }
        propeler.transform.Rotate(0, 0, rotateSpeed);
    }

    // POLYMORPHISM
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
