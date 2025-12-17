using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Code.Victim
{
    public class VictimManager : MonoBehaviour
    {
        [SerializeField] private GameObject victimPrefab;
        private GameObject world; //через serialize почему то не работает
        private Collider2D collier; //через serialize почему то не работает

        [SerializeField] private Transform parent;
        [SerializeField] private int maxAlive;


        [SerializeField, Tooltip("Время между спавнами")]
        private float spawnCycle = 0.5f;
        
        private bool isSpawning;
        private Coroutine _spawnRoutine;
        private WaitForSeconds _spawnDelay;

        private void Awake()
        {
            world = GameObject.FindWithTag("World");
            collier = world.GetComponentInChildren<Collider2D>();
            _spawnDelay = new WaitForSeconds(spawnCycle);
            StartSpawn();
        }


        private void OnEnable()
        {
            Alien.OnAbduct += CheckSpawnable;
        }

        private void OnDisable()
        {
            Alien.OnAbduct -= CheckSpawnable;
            StopSpawn();
        }

        private void CheckSpawnable()
        {
            if (isSpawning) return;
            StartSpawn();
        }

        private void StartSpawn()
        {
            if (_spawnRoutine != null) return;
            _spawnRoutine = StartCoroutine(SpawnLoop());
            isSpawning = true;
        }

        private void StopSpawn()
        {
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
                _spawnRoutine = null;
            }
            isSpawning = false;
        }

        private IEnumerator SpawnLoop()
        {
            while (GameManager.Instance.alive < maxAlive)
            {
                Instantiate(victimPrefab, RandomPointInBounds(collier.bounds), Quaternion.identity, parent);
                GameManager.Instance.IncreaseAlive();
                yield return _spawnDelay;
            }
            
            _spawnRoutine = null;
            isSpawning = false;
        }

        private Vector3 RandomPointInBounds(Bounds bounds)
        {
            float minX = bounds.size.x * -0.4f;
            float minY = bounds.size.y * -0.4f;

            return gameObject.transform.TransformPoint(
                new Vector2(
                    Random.Range(minX, -minX),
                    Random.Range(minY, -minY)
                )
            );
        }
        
    }
}