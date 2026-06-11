using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform _camera;

    [SerializeField] float _mouseSensitivity = 10f;
    [SerializeField] Vector2 _previousAxis;

    [SerializeField] private float _rotationX = 0f;
    [SerializeField] private float _rotationY = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _previousAxis = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 deltaAxis = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) - _previousAxis;

        _rotationY += Input.GetAxis("Mouse X") * _mouseSensitivity * Time.deltaTime * 0.01f; // (Yaw)
        _rotationX -= Input.GetAxis("Mouse Y") * _mouseSensitivity * Time.deltaTime * 0.01f; // (Pitch)

        _rotationX = Mathf.Clamp(_rotationX, -85f * Mathf.Deg2Rad, 85f * Mathf.Deg2Rad);

        Quaternion yaw = CreateQuaternion(Vector3.up, _rotationY);

        Quaternion pitch = CreateQuaternion(Vector3.right, _rotationX);

        _camera.rotation = yaw * pitch;
        _previousAxis = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
    }

    private Quaternion CreateQuaternion(Vector3 direction, float angle)
    {
        Vector3 normal = direction;
        normal.Normalize();
        float W = Mathf.Cos(angle / 2);
        float X = Mathf.Sin(angle / 2) * normal.x;
        float Y = Mathf.Sin(angle / 2) * normal.y;
        float Z = Mathf.Sin(angle / 2) * normal.z;
        return new Quaternion(X, Y, Z, W);
    }
}
