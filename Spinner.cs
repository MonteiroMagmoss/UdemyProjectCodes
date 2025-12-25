using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float rotationX = 0f;
    [SerializeField] float rotationY = 0f;
    [SerializeField] float rotationZ = 0f;

    [SerializeField] float rotationSpeed = 1f;

    void Start()
    {
        
    }
    void Update()
    {
        RotateObject();
    }
    void RotateObject()
    {
        float xValue = rotationX * rotationSpeed * Time.deltaTime;
        float yValue = rotationY * rotationSpeed * Time.deltaTime;
        float zValue = rotationZ * rotationSpeed * Time.deltaTime;
        transform.Rotate(xValue, yValue, zValue);
    }
}
