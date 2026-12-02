using UnityEngine;

public class MainManager : MonoBehaviour
{
    // ENCAPSULATION
    public static MainManager Instance { get; private set; }
    
    public GameObject carPrefab;
    public GameObject planePrefab;

    private Vector3 carPosition = new Vector3(-5, 0, 1.5f);
    private Vector3 planePosition = new Vector3(5, 0, 7.5f);

    private GameObject carPrefabLoc;
    private GameObject planePrefabLoc;

    public bool IsTurnOn;
    public bool IsMove;   

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;       
    }     

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {                
        SpawnVehicles();
    }

    // Update is called once per frame
    void Update()
    {
        if(carPrefabLoc.transform.position.z >= 120)
        {
            Reset();
        }
    }

    // ABSTRACTION
    private void SpawnVehicles()
    {
        carPrefabLoc = Instantiate(carPrefab, carPosition, carPrefab.transform.rotation);
        planePrefabLoc = Instantiate(planePrefab, planePosition, planePrefab.transform.rotation);
    }

    public string GetDataInfo()
    {
        Car carScript = carPrefab.GetComponent<Car>();
        Plane planeScript = planePrefab.GetComponent<Plane>();

        return carScript.GetData() + "\n" + planeScript.GetData();
    }
    
    public void TurnOn()
    {
        IsTurnOn = true;
    }

    public void Move()
    {
        IsMove = true;
    }

    public void Reset()
    {
        IsTurnOn = false;
        IsMove = false;
        
        Rigidbody carRb = carPrefabLoc.GetComponent<Rigidbody>();
        carRb.linearVelocity = Vector3.zero;
       
        Rigidbody planeRb = planePrefabLoc.GetComponent<Rigidbody>();
        planeRb.linearVelocity = Vector3.zero;

        Destroy(carPrefabLoc);
        Destroy(planePrefabLoc);
        SpawnVehicles();
    }
}
