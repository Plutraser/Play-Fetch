using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    public InputAction fireAction;
    public float DogDeployed = 0.5f;
    public float AllowDog = 0;

    // Start is called before the first frame update
    void Start()
    {
        fireAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (fireAction.triggered && Time.time > AllowDog)
        {
            AllowDog = Time.time + DogDeployed;
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
        }
    }
}
