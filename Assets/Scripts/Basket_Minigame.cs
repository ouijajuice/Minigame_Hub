using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Basket_Minigame : MonoBehaviour
{
    public float basketSpeed = 3.0f;
    public float startCountdown = 5.0f;
    public int totalDrops = 10;
    public GameObject[] ingredientPrefabs;

    private InputAction moveAction;
    private CharacterController characterController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // get the "Move" input action
        moveAction = InputSystem.actions.FindAction("Move");
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        Vector3 camRight = Camera.main.transform.right;
        camRight.z = 0f;
        camRight.y = 0f;

        Vector3 moveDirection = (camRight.normalized * moveInput.x);

        //Debug.Log($"Move Input: {moveInput}, Move Direction: {moveDirection}");
        characterController.Move(moveDirection * basketSpeed * Time.deltaTime);
    }

    public void InstantiateRandomPrefab(GameObject[] prefabs, Vector3 spawnPosition, Quaternion rotation)
    {
        if (prefabs.Length == 0)
        {
            Debug.LogWarning("No prefabs provided for instantiation.");
            return;
        }
        int randomIndex = Random.Range(0, prefabs.Length);
        GameObject selectedPrefab = prefabs[randomIndex];
        Instantiate(selectedPrefab, spawnPosition, rotation);
    }

}