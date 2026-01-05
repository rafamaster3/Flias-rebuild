using UnityEngine;
using System.Collections.Generic;

//Create a list of Collectible as script object

[CreateAssetMenu(fileName = "Collection", menuName = "Scriptable Objects/Collection")]
public class Collection : ScriptableObject
{
    public List<Collectible> collection;
}
