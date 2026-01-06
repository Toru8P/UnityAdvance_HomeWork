using System;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> targets;

    void Update()
    {
        float maxZ = float.MinValue;
        foreach (var target in targets)
        {
            if (target != null && target.transform.position.z > maxZ)
            {
                maxZ = target.transform.position.z;
            }
        }

        transform.position = Vector3.Lerp(transform.position, new Vector3(transform.position.x, transform.position.y, maxZ), 5f * Time.deltaTime);
    }
}
