// DoorAutoSetup.cs — à mettre sur le groupe "Portes"
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DoorAutoSetup : MonoBehaviour
{
    [SerializeField] float openAngle = 90f;

    void Start()
    {
        var doors = new List<Transform>();
        foreach (Transform t in transform)
            if (t.GetComponent<MeshRenderer>() != null && t.GetComponent<Door>() == null) doors.Add(t);

        foreach (var door in doors)
        {
            var b = door.GetComponent<MeshRenderer>().bounds;   // boîte de la porte dans le monde
            bool wideX = b.size.x >= b.size.z;                 // sens de la largeur
            Vector3 hingePos = wideX
                ? new Vector3(b.min.x, b.min.y, b.center.z)
                : new Vector3(b.center.x, b.min.y, b.min.z);

            var hinge = new GameObject("Charniere_" + door.name).transform;
            hinge.SetParent(transform, false);
            hinge.SetPositionAndRotation(hingePos, Quaternion.identity);
            door.SetParent(hinge, true);

            if (door.GetComponent<Collider>() == null) door.gameObject.AddComponent<MeshCollider>();
            if (door.GetComponent<XRSimpleInteractable>() == null) door.gameObject.AddComponent<XRSimpleInteractable>();
            door.gameObject.AddComponent<Door>().Init(hinge, openAngle);
        }
        Debug.Log($"{doors.Count} portes rendues ouvrables");
    }
}