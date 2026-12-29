using Gameplay;
using IA.Modules;
using IA.Modules.Base;
using UnityEngine;
using static IA.EnemyState;

namespace IA
{
    [RequireComponent(typeof(MovementModule), typeof(AttackModule), typeof(HealthModule))]
    public class EnemyController : MonoBehaviour
    {
        static Transform _Player;
        internal static Vector2 Target
        {
            get
            {
                if (!_Player) _Player = GameObject.FindWithTag("Player")?.transform;
                
                return _Player ? _Player.position : Vector2.zero;
            }
        }
        
        [SerializeField] internal int score;
        
        internal EnemyState state = Birth;
        EnemyState _checkedState = Check;
        
        void Start() => EnterBirth();
        
        void Update()
        {
            if (Time.timeScale == 0 || state == _checkedState) return;
            
            _checkedState = state;
            
            switch (state)
            {
                case Walk: EnterWalk(); break;
                case Stop: EnterStop(); break;
                case Attack: EnterAttack(); break;
                case Struck: EnterStruck(); break;
                case Dead: EnterDead(); break;
            }
        }
        
        void EnterBirth()
        {
            GetComponent<UpgradeModule>()?.Upgrade();
            GetComponent<CanvasModule>()?.DisplayHealth(TryGetComponent(out HealthModule module) ? module.health : 0);
            state = Walk;
        }

        void EnterWalk() => GetComponent<Animator>()?.Play("Walk");

        void EnterStop()
        {
            GetComponent<Animator>()?.Play("Idle");
            GetComponent<AttackModule>()?.WaitToAttack();
        }

        void EnterAttack()
        {
            _checkedState = Check;
            GetComponent<Animator>()?.Play("Attack");
            GetComponent<AttackModule>()?.RealizeAttack();
        }

        void EnterStruck()
        {
            _checkedState = Check;
            GetComponent<CanvasModule>()?.DisplayHealth(TryGetComponent(out HealthModule module) ? module.health : 0);
            GetComponent<MovementModule>()?.StartAction();
            GetComponent<Animator>()?.Play("Struck");
        }

        void EnterDead()
        {
            ScoreController.Score(score);
            GetComponent<BoxCollider2D>().enabled = false;
            GetComponent<CanvasModule>()?.DisplayHealth(0);
            foreach (ModuleController module in GetComponents<ModuleController>()) module.enabled = false;
            GetComponent<Animator>()?.Play("Die");
        }
        
        internal void StopCombat()
        {
            enabled = false;
            foreach (ModuleController module in GetComponents<ModuleController>()) module.enabled = false;
            if (TryGetComponent(out Animator animator)) animator.enabled = false;
        }

        void Die() => Destroy(gameObject); 
    }
}
