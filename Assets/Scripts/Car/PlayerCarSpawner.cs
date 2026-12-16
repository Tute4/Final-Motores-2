using UnityEngine;
using Unity.Cinemachine;

public class PlayerCarSpawner : MonoBehaviour
{
    [SerializeField]
    GameObject[] carPrefabs;

    [Header("Camera")]
    [SerializeField]
    CinemachineCamera cinemachineCamera;

    [Header("Menu")]
    [SerializeField]
    bool isMainMenu = false;

    GameObject instantiatePlayerCar = null;

    int carIndex = 0;

    static GameObject selectedCarPrefab = null;

    Quaternion carRotation = Quaternion.identity;

    void Start()
    {
        if (isMainMenu)
        {
            instantiatePlayerCar = Instantiate(carPrefabs[carIndex].GetComponent<CarHandler>().CarMeshRenderer.gameObject);
            selectedCarPrefab = carPrefabs[carIndex];
        }
        else
        {
            if (selectedCarPrefab != null)
                instantiatePlayerCar = Instantiate(selectedCarPrefab);
            else instantiatePlayerCar = Instantiate(carPrefabs[0]);
        }


        if (cinemachineCamera != null)
            cinemachineCamera.Follow = instantiatePlayerCar.transform;
    }

    void Update()
    {
        if (isMainMenu)
        {
            instantiatePlayerCar.transform.Rotate(new Vector3(0, 0, 20) * Time.deltaTime);

            carRotation = instantiatePlayerCar.transform.rotation;
        }
    }

    void ChangeCar()
    {
        Destroy(instantiatePlayerCar);

        instantiatePlayerCar = Instantiate(carPrefabs[carIndex].GetComponent<CarHandler>().CarMeshRenderer.gameObject);

        selectedCarPrefab = carPrefabs[carIndex];

        instantiatePlayerCar.transform.rotation = carRotation;

    }

    public void OnNextCarClicked()
    {
        carIndex++;

        if(carIndex > carPrefabs.Length - 1)
            carIndex = 0;

        ChangeCar();
        
    }

    public void OnPreviousCarClicked()
    {
        carIndex--;

        if (carIndex < 0)
            carIndex = carPrefabs.Length - 1;

        ChangeCar();
        
    }
}
