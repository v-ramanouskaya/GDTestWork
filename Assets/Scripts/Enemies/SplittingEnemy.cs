using UnityEngine;

namespace Enemies
{
    public class SplittingEnemy : Enemie
    {
        [SerializeField] private GameObject smallEnemyPrefab;
        
        private int numberToSpawn = 2;
        private float spawnSpread = 1.5f;

        protected override void Die()
        {
            base.Die();

            for (int i = 0; i < numberToSpawn; i++)
            {
                var smallEnemy = Instantiate(smallEnemyPrefab, transform.position, Quaternion.identity);
                var enemyComponent = smallEnemy.GetComponent<Enemie>();

                enemyComponent.Hp *= 0.5f;
                enemyComponent.Damage *= 0.5f;
                enemyComponent.AtackSpeed *= 1.2f;
            }
        }
    }
}