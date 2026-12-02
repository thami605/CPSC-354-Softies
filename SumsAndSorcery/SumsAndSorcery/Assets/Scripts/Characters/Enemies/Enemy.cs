using UnityEngine;

public class Enemy : CharacterBase
{
    [SerializeField] private string _enemyID;
    [SerializeField] private int _startingHealth = 30;
    [SerializeField] private int _damage = 5;

    [Header("Attack Variance")]
    [Tooltip("Each attack deals a random amount between damage - variance and damage + variance")]
    [SerializeField] private int _damageVariance = 2;

    [Header("Boss Stats")]
    [Tooltip("Health multiplier when this enemy is spawned as the boss")]
    [SerializeField] private float _bossHealthMultiplier = 3f;
    [Tooltip("Damage multiplier when this enemy is spawned as the boss")]
    [SerializeField] private float _bossDamageMultiplier = 2f;
    [Tooltip("How much bigger the boss is drawn")]
    [SerializeField] private float _bossScale = 1.5f;
    [SerializeField] private Color _bossTint = new Color(1f, 0.45f, 0.45f);

    private int _currentDamage;
    private int _currentVariance;

    public bool isBoss { get; private set; }
    public int damage => _currentDamage;
    public int minDamage => Mathf.Max(0, _currentDamage - _currentVariance);
    public int maxDamage => _currentDamage + _currentVariance;
    public string enemyID => _enemyID;

    //Sets up a normal enemy
    public void MakeEnemy()
    {
        MakeEnemy(false);
    }//end MakeEnemy

    //Sets up the enemy, scaling up its stats if it is the boss
    public void MakeEnemy(bool boss)
    {
        isBoss = boss;

        if (boss == false)
        {
            _currentDamage = _damage;
            _currentVariance = _damageVariance;
            MakeCharacter(_startingHealth);
            return;
        }//end if

        _currentDamage = Mathf.RoundToInt(_damage * _bossDamageMultiplier);
        _currentVariance = Mathf.RoundToInt(_damageVariance * _bossDamageMultiplier);
        MakeCharacter(Mathf.RoundToInt(_startingHealth * _bossHealthMultiplier));

        //Make the boss look different (bigger and tinted)
        foreach (UnityEngine.UI.Image image in GetComponentsInChildren<UnityEngine.UI.Image>())
        {
            image.color = _bossTint;
            image.transform.localScale *= _bossScale;
        }//end foreach
        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
        {
            sprite.color = _bossTint;
        }//end foreach
    }//end MakeEnemy

    //Rolls the damage for one attack
    public int RollDamage()
    {
        return Random.Range(minDamage, maxDamage + 1);
    }//end RollDamage

    //Attacks the target for a random amount within the damage range
    public void Attack(CharacterBase Target)
    {
        if(Target == null || IsAlive() == false)
        {
            return;
        }//end if

        int amount = RollDamage();
        Target.TakeDamage(amount);

        Debug.Log(_enemyID + " attacked for " + amount);
    }//end Attack

}//end Enemy
