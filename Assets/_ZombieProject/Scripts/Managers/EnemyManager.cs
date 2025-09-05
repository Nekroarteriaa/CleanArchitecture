using System;
using _ZombieProject.Scripts.Base;
using UnityEngine;

namespace _ZombieProject.Scripts.Managers
{
    public class EnemyManager : Singleton<EnemyManager>
    {
        public Transform[] SpawnPoints;
        
        [SerializeField]
        private GameObject normalZombiePrefab;
        
        [SerializeField]
        private GameObject bossZombiePrefab;
        
        [SerializeField]
        private int bossZombieInterval = 5;
        
        private int normalZombieCount = 0;

        private void OnEnable()
        {
            EventManager.GameStarted += OnGameStarted;
            EventManager.EnemyKilled += SpawnZombie;
        }

        private void OnDisable()
        { 
            EventManager.GameStarted -= OnGameStarted;
            EventManager.EnemyKilled -= SpawnZombie;
        }
        
        private void OnGameStarted()
        {
            SpawnZombie();
        }
        
        private void SpawnZombie()
        {
            if (normalZombieCount < bossZombieInterval)
            {
                GameObject normalZombie = SpawnManager.Instance.GetNormalZombie().gameObject;
                normalZombie.transform.position = GetRandomSpawnPoint();
                normalZombie.SetActive(true);
                normalZombieCount++;
            }
            else
            {
                GameObject normalZombie = SpawnManager.Instance.GetBossZombie().gameObject;
                normalZombie.transform.position = GetRandomSpawnPoint();
                normalZombie.SetActive(true);
                normalZombieCount = Mathf.Min(0, normalZombieCount);
            }
        }
        
        private Vector3 GetRandomSpawnPoint()
        {
            if(SpawnPoints.Length <= 0)
                return Vector3.zero;
            
            return SpawnPoints[UnityEngine.Random.Range(0, SpawnPoints.Length)].position;
        }
    }
}