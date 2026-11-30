using Newtonsoft.Json.Bson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Teleporter Other;
    void Start()
    {
        
    }

    void Update()   
    {
        
    }
    private void OnTriggerStay(Collider other)
    {
        float zPos = transform.worldToLocalMatrix.MultiplyPoint3x4(other.transform.position).z;

        if (zPos < 0) Teleport(other.transform);
    }

    private void Teleport(Transform obj)
    {
        //POSITION
        Vector3 localPos = transform.worldToLocalMatrix.MultiplyPoint3x4(obj.position);
        localPos = new Vector3(-localPos.x,localPos.y,-localPos.z);
        obj.position =  Other.transform.localToWorldMatrix.MultiplyPoint3x4(localPos);


        //ROTATION
        Quaternion difference = Other.transform.rotation * Quaternion.Inverse(transform.rotation * Quaternion.Euler(0, 180, 0));
        obj.rotation = difference * obj.rotation;
    }
    
    private void OntriggerEnter(Collider other)
    {
        other.gameObject.layer = 7;
    }
    private void OntriggerExit(Collider other)
    {
        other.gameObject.layer = 6;
    }
}
