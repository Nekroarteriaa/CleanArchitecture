using System;
using UnityEngine;

namespace _ZombieProject.Scripts.Managers
{
    public static class EventManager
    {
        public static Action GameStarted;
        public static Action GameEnded;

        public static Action<Vector2> LastestMovementInput;
        public static Action<Vector2> LastestMousePosition;

        public static Action EnemySpawned;
        public static Action EnemyKilled;

        public static Action<int> AddScoreToPlayer;
        public static Action<int> PlayerReceivedDamage;
        public static Action PlayerKilled;

        public static Action PistolWeaponSelected;
        public static Action RiffleWeaponSelected;
        public static Action WeaponFireStarted;
        public static Action WeaponFireStopped;

        public static Action<AudioClip> PlaySFX;
        public static Action<AudioClip> PlayBGM;
    }
}