using UnityEngine;

public class QuickTest : MonoBehaviour
{
    public KeyCode testKey = KeyCode.T;
    
    void Update()
    {
        if (Input.GetKeyDown(testKey))
        {
            SpawnTestNote();
        }
    }
    
    void SpawnTestNote()
    {
        NoteGenerator generator = FindAnyObjectByType<NoteGenerator>();
        if (generator != null && generator.notePrefab != null && generator.spawnPoints.Length > 0)
        {
            GameObject note = Instantiate(generator.notePrefab, generator.spawnPoints[0].position, Quaternion.identity);
            RhythmTarget target = note.GetComponent<RhythmTarget>();
            
            if (target != null && generator.hitAreas.Length > 0)
            {
                target.targetTime = Time.time + 2f;
                target.hitArea = generator.hitAreas[0];
            }
            
            Debug.Log("Note spawned in line 1");
        }
    }
}