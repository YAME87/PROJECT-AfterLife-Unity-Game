using System;
using UnityEngine;
[ExecuteAlways]

public class EnableDepthTexture : MonoBehaviour
{
    void OnEnable()
    {
       GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
    }
}
