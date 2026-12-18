using UnityEngine;

 public enum ObjectType { Food, Garbage, Predator }
  public class Spawner : MonoBehaviour {
    [Header("Prefab Assignments")] 
    public GameObject foodPrefab;
    public GameObject garbagePrefab;
    public GameObject predatorPrefab;
    private float timer = 0f;
    private bool canSpawn = true;
    private void Update() {
        timer += Time.deltaTime;
        if (timer >= Tuning.spawnInterval) 
        {
            timer = 0f;
            SpawnRandomObject();
        }
    }
    public void SpawnRandomObject() {
        ObjectType selectedType = (ObjectType)Random.Range(0, 3);
        GameObject selectedPrefab = selectedType switch {
            ObjectType.Food => foodPrefab, ObjectType.Garbage => garbagePrefab, ObjectType.Predator => predatorPrefab, _ => null };
        if (selectedPrefab == null) return;
        bool spawnOnLeft = Random.value > 0.5f;
        float spawnX = spawnOnLeft ? -Tuning.spawnXMargin : Tuning.spawnXMargin;
        float spawnY = Random.Range(Tuning.minSpawnY, Tuning.maxSpawnY);
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);
        GameObject spawned = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);
        // Set scale for Food and Garbage to itemBaseScale
        if (selectedType == ObjectType.Food || selectedType == ObjectType.Garbage) {
            spawned.transform.localScale = Vector3.one * Tuning.itemBaseScale;
        }
        if (selectedType == ObjectType.Predator) {
            spawned.transform.localScale = new Vector3(Tuning.predatorBaseScale, Tuning.predatorBaseScale, 1f);
        }
        // Flip predator spawning from left edge to face right
        if (selectedType == ObjectType.Predator && spawnOnLeft) {
            SpriteRenderer sr = spawned.GetComponent<SpriteRenderer>();
            if (sr != null) {
                sr.flipX = true;
            }
        }
        ObjectMover mover = spawned.GetComponent<ObjectMover>();
        if (mover == null) {
            mover = spawned.AddComponent<ObjectMover>();
        }   
        mover.direction = spawnOnLeft ? 1.0f : -1.0f; 
    }

    public void ClearAllSpawnedItems() {
        GameObject[] foodItems = GameObject.FindGameObjectsWithTag("Food");
        GameObject[] garbageItems = GameObject.FindGameObjectsWithTag("Garbage");
        GameObject[] predatorItems = GameObject.FindGameObjectsWithTag("Predator");

        foreach (var item in foodItems) {
            if (item != null) Destroy(item);
        }
        foreach (var item in garbageItems) {
            if (item != null) Destroy(item);
        }
        foreach (var item in predatorItems) {
            if (item != null) Destroy(item);
        }
    }

    public void StopSpawning() {
        canSpawn = false;
    }

    public void ResetSpawner() {
        canSpawn = true;
        timer = 0f;
        ClearAllSpawnedItems();
    }
}
public class ObjectMover : MonoBehaviour {
    public float direction = -1.0f;
    private void Update() {
        transform.Translate(Vector3.right * direction * Tuning.objectMoveSpeed * Time.deltaTime);
        if (Mathf.Abs(transform.position.x) > Tuning.spawnXMargin + 2.0f) {
            Destroy(gameObject);
        } 
    }
}