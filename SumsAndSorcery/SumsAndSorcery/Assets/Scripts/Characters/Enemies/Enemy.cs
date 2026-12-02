using UnityEngine;

public class Enemy : CharacterBase
{
    [SerializeField] private string _enemyID;
    [SerializeField] private int _startingHealth = 30;
    [SerializeField] private int _damage = 5;

    public int damage => _damage;

    public void MakeEnemy()
    {
        MakeCharacter(_startingHealth);
    }//end MakeEnemy

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Attack(CharacterBase Target)
    {
        if(Target == null || IsAlive() == false)
        {
            return;
        }//end if

        Target.TakeDamage(_damage);

        Debug.Log(_enemyID + " attacked for " + _damage);
    }//end Attack

}//end Enemy
