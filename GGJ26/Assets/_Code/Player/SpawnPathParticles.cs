using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpawnPathParticles : MonoBehaviour
{
    private bool _keyCollected;

    //Variables para el path de las particulas
    public Transform player;
    public Transform target;
    public GameObject particlePrefab;
    public float spacing = 1f;
    private NavMeshPath path;
    private List<GameObject> spawnedParticles = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        path = new NavMeshPath();
        _keyCollected = false;
    }
    //Aqui se dibuja el camino desde el player hasta la Key, no se actualiza en tiempo real poke gasta muchos recursos y no pude resolverlo xd
    public void DrawPath()
    {
        if(_keyCollected == false)
        {
            if (NavMesh.CalculatePath(player.position, target.position, NavMesh.AllAreas, path))
            {
                for (int i = 0; i < path.corners.Length - 1; i++)
                {
                    Vector3 start = path.corners[i];
                    Vector3 end = path.corners[i + 1];

                    float distance = Vector3.Distance(start, end);
                    int steps = Mathf.FloorToInt(distance / spacing);

                    for (int j = 0; j < steps; j++)
                    {
                        Vector3 pos = Vector3.Lerp(start, end, j / (float)steps);
                        GameObject p = Instantiate(particlePrefab, pos + Vector3.up * 0.1f, Quaternion.identity);
                        spawnedParticles.Add(p);
                    }
                }
            }
        }
    }
    //Aqui limpia las particulas
    public void ClearParticles()
    {
        foreach (var p in spawnedParticles)
                Destroy(p);

        spawnedParticles.Clear();
        
    }
    //Aqui limpia las particulas una vez que se recogio la llave, aumenta el numero de llaves conseguidas que esta en el script de WinCondition y este objeto se descativa
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _keyCollected = true;
            ClearParticles();
            WinCondition.KeysCollected++;
            this.gameObject.SetActive(false);
        }
    }
}
