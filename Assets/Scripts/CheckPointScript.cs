using System;
using UnityEngine;

public class CheckPointScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ankle"))
        {
            Debug.Log(other.gameObject.name);
            GetComponent<Renderer>().material.color = Color.green;
        }
        
    }
}
