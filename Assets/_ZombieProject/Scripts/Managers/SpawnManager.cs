using System;
using System.Collections.Generic;
using _ZombieProject.Scripts.Base;
using UnityEngine;

namespace _ZombieProject.Scripts.Managers
{
    public class SpawnManager : Singleton<SpawnManager>
    {
        [SerializeField] 
        private Transform bulletPrefab;

        [SerializeField] 
        private int bullerPoolSize = 20;

        [SerializeField] 
        private Transform normalZombiePrefab;
        
        [SerializeField]
        private int normalZombiePoolSize = 20;
        
        [SerializeField]
        private Transform bossZombiePrefab;
        
        [SerializeField]
        private int bossZombiePoolSize = 20;
        
        private Queue<Transform> bulletPool;
        private Queue<Transform> normalZombiePool;
        private Queue<Transform> bossZombiePool;

        private void Start()
        {
            PopulateDesiredPoolQueue(bulletPool, bulletPrefab, bullerPoolSize);
            PopulateDesiredPoolQueue(normalZombiePool, normalZombiePrefab, normalZombiePoolSize);
            PopulateDesiredPoolQueue(bossZombiePool, bossZombiePrefab, bossZombiePoolSize);;
        }
        
        public Transform GetBullet()
        {
            if(bulletPool.Count > 0)
                return bulletPool.Dequeue();
            return Instantiate(bulletPrefab, Vector3.zero, Quaternion.identity);
        }
        
        public Transform GetNormalZombie()
        {
            if(normalZombiePool.Count > 0)
                return normalZombiePool.Dequeue();
            return Instantiate(normalZombiePrefab, Vector3.zero, Quaternion.identity);
        }
        
        public Transform GetBossZombie()
        {
            if(bossZombiePool.Count > 0)
                return bossZombiePool.Dequeue();
            return Instantiate(bossZombiePrefab, Vector3.zero, Quaternion.identity);
        }
        
        public void ReturnBullet(Transform bullet)
        {
            bullet.gameObject.SetActive(false);
            bulletPool.Enqueue(bullet);
        }
        
        public void ReturnNormalZombie(Transform zombie)
        {
            zombie.gameObject.SetActive(false);
            normalZombiePool.Enqueue(zombie);
        }
        
        public void ReturnBossZombie(Transform zombie)
        {
            zombie.gameObject.SetActive(false);
            bossZombiePool.Enqueue(zombie);
        }

        private void PopulateDesiredPoolQueue(Queue<Transform> pool, Transform prefab, int poolSize)
        {
            if (pool == null)
                pool = new Queue<Transform>();
            
            
            for (int i = 0; i < poolSize; i++)
            {
                var instance = Instantiate(prefab, Vector3.zero, Quaternion.identity);
                instance.gameObject.SetActive(false);
                pool.Enqueue(instance);
            }
        }
    }
}