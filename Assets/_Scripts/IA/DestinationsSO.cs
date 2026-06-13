using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DestinationsSO", menuName = "Scriptable Objects/DestinationsSO")]
public class DestinationsSO : ScriptableObject
{
    [SerializeField] public List<Vector3> destinationsList = new List<Vector3>();
}
