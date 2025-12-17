using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UFO : MonoBehaviour
{
    [SerializeField] private float hoverAmplitude = 0.2f;
    [SerializeField] private float hoverFrequency = 2f;

    private Vector3 _basePosition;

    private void Start()
    {
        _basePosition = transform.position;
    }

    private void Update()
    {
        var offset = Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
        transform.position = _basePosition + Vector3.up * offset;
    }
}
