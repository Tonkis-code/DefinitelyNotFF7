using DefinitelyNotFF7.api.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DefinitelyNotFF7.api.Services
{
    // Combat rules for a single action. Each method changes the Battle it is given
    // and returns the damage dealt, so callers can report it later.
    // Methods that break a rule (e.g. not enough ATB) throw InvalidOperationException.
    public class BattleService
    {
        // Basic attack: deals the character's Attack as damage and gains 1 ATB (capped at MaxAtb).
        // Math.Max(0, ...) keeps HP from going below zero.
        public int Attack(Battle battle)
        {
            int damage = battle.Character.Attack;
            battle.Enemy.CurrentHealth = Math.Max(0, battle.Enemy.CurrentHealth - damage);
            battle.Character.CurrentAtb = Math.Min(battle.Character.MaxAtb, battle.Character.CurrentAtb + 1);
            return damage;
        }

        // The enemy's hit on the character. The only place the enemy deals damage.
        // If the character is defending, damage is halved, then IsDefending is cleared
        // so a defense only blocks one hit.
        public int EnemyAttack(Battle battle)
        {
            int damage = battle.Character.IsDefending ? battle.Enemy.Attack / 2 : battle.Enemy.Attack;
            battle.Character.IsDefending = false;
            battle.Character.CurrentHealth = Math.Max(0, battle.Character.CurrentHealth - damage);
            return damage;
        }

        // Deals no damage. Sets IsDefending for EnemyAttack to read, and gains 1 ATB.
        public void Defend(Battle battle)
        {
            battle.Character.IsDefending = true;
            battle.Character.CurrentAtb = Math.Min(battle.Character.MaxAtb, battle.Character.CurrentAtb + 1);
        }

        // Ability: costs 1 ATB, deals 2x Attack.
        public int Braver(Battle battle)
        {
            if (battle.Character.CurrentAtb < 1)
            {
                throw new InvalidOperationException("Not Enough ATB!");
            }
            battle.Character.CurrentAtb -= 1;
            int damage = battle.Character.Attack * 2;
            battle.Enemy.CurrentHealth = Math.Max(0, battle.Enemy.CurrentHealth - damage);
            return damage;
        }

        // Ability: costs 2 ATB, deals 4x Attack.
        public int FocusedThrust(Battle battle)
        {
            if (battle.Character.CurrentAtb < 2)
            {
                throw new InvalidOperationException("Not Enough ATB!");
            }
            battle.Character.CurrentAtb -= 2;
            int damage = battle.Character.Attack * 4;
            battle.Enemy.CurrentHealth = Math.Max(0, battle.Enemy.CurrentHealth - damage);
            return damage;
        }

        // Sets Battle.Winner to the winner's name once someone reaches 0 HP.
        // Leaves it null while the battle is still going.
        public void CheckWinner(Battle battle)
        {
            if (battle.Enemy.CurrentHealth == 0)
            {
                battle.Winner = battle.Character.Name;
            }
            else if (battle.Character.CurrentHealth == 0)
            {
                battle.Winner = battle.Enemy.Name;
            }
        }
    }
}
