using Unity.VisualScripting;
using UnityEngine;

public class NpcSpawner : MonoBehaviour
{

    [SerializeField] private Transform npcSpawnPoint;
    [SerializeField] private GameObject npcPrefab;
    private GameObject npc;
    private int currentAmount = 0;
    private int maxAmount = 20;

    void Start()
    {
        
    }

    void FixedUpdate()
    {
        if (npc == null)
        {
            SpawnNpc();
        }
    }

    private void SpawnNpc()
    {
        if (currentAmount >= maxAmount) return;
        npc = Instantiate(npcPrefab, npcSpawnPoint.position, Quaternion.identity);
        npc.GetComponent<ClientController>().requiredPoints = 100 + (currentAmount * 1000);
        currentAmount++;
    }
}