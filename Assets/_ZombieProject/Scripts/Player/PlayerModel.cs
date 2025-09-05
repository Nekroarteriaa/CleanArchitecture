using System;
using _ZombieProject.Scripts.Managers;
using UnityEngine;

namespace _ZombieProject.Scripts.Player
{
    public class PlayerModel: MonoBehaviour
    {
        public int MaxPlayerHealth;
        
        [SerializeField]
        private float moveSpeed;
        
        [SerializeField]
        private float rotateSpeed;
        
        private int currentPlayerHealth;

        private void OnEnable()
        {
            currentPlayerHealth = MaxPlayerHealth;
            EventManager.PlayerReceivedDamage += ReduceHealth;
        }

        private void OnDisable()
        {
            EventManager.PlayerReceivedDamage -= ReduceHealth;
        }

        private void ReduceHealth(int damage)
        {
            currentPlayerHealth -= damage;
            
            if(currentPlayerHealth <= 0)
                EventManager.PlayerKilled?.Invoke();
        }
    }
}