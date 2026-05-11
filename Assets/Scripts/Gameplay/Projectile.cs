using UnityEngine;

namespace CitadelExpedition.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 14f;
        [SerializeField] private float hitRadius = 0.3f;
        [SerializeField] private float maxLifetime = 4f;

        private Enemy target;
        private int damage;
        private float life;

        public void Launch(Enemy target, int damage)
        {
            this.target = target;
            this.damage = damage;
        }

        void Update()
        {
            life += Time.deltaTime;
            if (life > maxLifetime) { Destroy(gameObject); return; }

            if (target == null) { Destroy(gameObject); return; }

            Vector3 toTarget = target.transform.position - transform.position;
            float dist = toTarget.magnitude;
            if (dist <= hitRadius)
            {
                target.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
            transform.position += toTarget.normalized * speed * Time.deltaTime;
        }
    }
}
