using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;

public class mapUpdate : MonoBehaviour
{
    [SerializeField] private Collider2D mapBoundary;
    [SerializeField] private Transform destination;
    [SerializeField] private CinemachineCamera vcam;
    [SerializeField] private int cardsRequired = 5;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.owned.Count < cardsRequired)
        {
            Debug.Log("Not enough cards yet");
            return; 
        }
        if (!other.CompareTag("Player")) return;

        Vector3 oldPos = other.transform.position;
        other.transform.position = destination.position;

        var confiner = vcam.GetComponent<CinemachineConfiner2D>();
        confiner.BoundingShape2D = mapBoundary;
        confiner.InvalidateBoundingShapeCache();

        // snap the camera
        vcam.OnTargetObjectWarped(other.transform, destination.position - oldPos);
    }

}
