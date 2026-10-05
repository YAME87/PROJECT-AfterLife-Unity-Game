using System;
using UnityEngine;
[ExecuteAlways]

public class depthTextureMode : MonoBehaviour
{
    void OnEnable()
    {
       GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
    }
}
