using UnityEngine;

public class PlateLowerCube : MonoBehaviour
{
    [Header("Перетащи сюда свой Cube (4)")]
    public Transform cubeToLower;

    [Header("На сколько метров опустить вниз")]
    public float lowerDistance = 3f;

    [Header("Скорость опускания")]
    public float speed = 2f;

    private bool isActivated = false;
    private Vector3 targetPosition;

    void Start()
    {
        if (cubeToLower != null)
        {

            targetPosition = cubeToLower.position - new Vector3(0, lowerDistance, 0);
        }
    }

    void Update()
    {

        if (isActivated && cubeToLower != null)
        {
            cubeToLower.position = Vector3.MoveTowards(cubeToLower.position, targetPosition, speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (!isActivated && (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null))
        {
            isActivated = true;
        }
    }
}
