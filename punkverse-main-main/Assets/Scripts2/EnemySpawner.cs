using System.Collections; 
using UnityEngine; 
public class EnemySpawner : MonoBehaviour 
{ 
 [SerializeField] private Transform[] spawnPoints; 
[SerializeField] private GameObject enemyPrefab; 
[SerializeField] private float timeToSpawn; 
void Start() 
{ 
    StartCoroutine(Spawner()); 
} 
private void Spawn () 
{ 
   GameObject enemy = Instantiate (enemyPrefab); 
   enemy.transform.position = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)].position; } 
IEnumerator Spawner() 
{ 
    while(true) 
    { 
        yield return new WaitForSeconds(timeToSpawn); 
        Spawn(); 
    } 
} 
        
}