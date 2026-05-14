using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CinemaCamera : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera vcam;

    [HideInInspector] public Transform target;
    // Start is called before the first frame update
    void Start()
    {
        vcam.LookAt = target;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
