using System;
using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    [SerializeField] private Text _valueText;
    [SerializeField] private Transform _gameObject;
    [SerializeField] private Transform _anchor;
    [SerializeField] private Transform _anchorTarget;

    public float W = 0;
    [Range(-1, 1)] public float X = 1;
    [Range(-1, 1)] public float Y = 0;
    [Range(-1, 1)] public float Z = 0;

    public float deltaW = 0;
    [Range(-1, 1)] public float deltaX = 1;
    [Range(-1, 1)] public float deltaY = 0;
    [Range(-1, 1)] public float deltaZ = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetCurrentValue();
        string result = GetValue();
        // RevertMath();
        SetAnchor();
        _valueText.text = result;
        Debug.Log(result);
    }

    // Update is called once per frame
    void Update()
    {
        MathWay();
        _gameObject.rotation = new Quaternion(X, Y, Z, W);
        _valueText.text = GetValue();
        GetCurrentValue();
        SetAnchor();
    }

    private string GetValue()
    {
        Quaternion quaternion = _gameObject.rotation;
        string result = $"Quaternion: W: {quaternion.w}, X: {quaternion.x}, Y: {quaternion.y}, Z: {quaternion.z}";
        return result;
    }

    private void GetCurrentValue()
    {
        Quaternion quaternion = _gameObject.rotation;
        W = quaternion.w;
        X = quaternion.x;
        Y = quaternion.y;
        Z = quaternion.z;
    }

    private void MathWay()
    {
        Vector3 normal = new Vector3(deltaX, deltaY, deltaZ);
        normal.Normalize();
        float theta = (deltaW / 2) * Mathf.Deg2Rad;
        W = Mathf.Cos(theta);
        X = Mathf.Sin(theta) * normal.x;
        Y = Mathf.Sin(theta) * normal.y;
        Z = Mathf.Sin(theta) * normal.z;
    }
    
    private void SetAnchor()
    {
        Vector3 anchorDirection = new Vector3(deltaX, deltaY, deltaZ);
        _anchorTarget.position = anchorDirection;
        _anchor.LookAt(anchorDirection);
    }
}
