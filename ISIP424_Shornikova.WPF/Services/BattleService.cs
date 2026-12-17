using ISIP424_Shornikova.WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP424_Shornikova.WPF.Services
{
    public class BattleService
    {
        private readonly Random _rnd = new Random();

        public string PlayerAttack(Player player, Enemy target)
        {
            player.IsDefending = false;

            if (player.IsFrozen)
            {
                player.IsFrozen = false;
                return player.Name + " заморожен и пропускает ход!";
            }

            int damage = player.TotalAttack - target.Defense;
            if (damage < 1)
            {
                damage = 1;
            }

            target.TakeDamage(damage);
            return player.Name + " атакует " + target.Name + " и наносит " + damage + " урона";
        }

        public string PlayerDefend(Player player)
        {
            if (player.IsFrozen)
            {
                player.IsFrozen = false;
                player.IsDefending = false;
                return player.Name + " заморожен и не может защищаться!";
            }

            player.IsDefending = true;
            return player.Name + " встаёт в защиту (40% шанс уклонения или блок)";
        }

        public List<string> EnemiesTurn(Player player, List<Enemy> enemies)
        {
            List<string> logs = new List<string>();

            foreach (Enemy enemy in enemies)
            {
                if (!enemy.IsAlive || !player.IsAlive)
                {
                    continue;
                }

                if (player.IsDefending && _rnd.NextDouble() < 0.40)
                {
                    logs.Add(player.Name + " полностью уклонился от атаки " + enemy.Name + "!");
                    continue;
                }

                int rawDamage = enemy.Attack;
                bool isCrit = _rnd.NextDouble() < enemy.CritChance;
                if (isCrit)
                {
                    rawDamage = rawDamage * 2;
                }

                int effectiveDefense = player.TotalDefense;
                if (enemy.IgnoresDefense)
                {
                    effectiveDefense = 0;
                }

                if (player.IsDefending && effectiveDefense > 0)
                {
                    double blockMultiplier = 0.70 + (_rnd.NextDouble() * 0.30);
                    int blockedDefense;
                    if (int.TryParse((effectiveDefense * blockMultiplier).ToString("0"), out blockedDefense))
                    {
                        effectiveDefense = blockedDefense;
                    }
                }

                int finalDamage = rawDamage - effectiveDefense;
                if (finalDamage < 1)
                {
                    finalDamage = 1;
                }

                player.TakeDamage(finalDamage);

                string critText = "";
                if (isCrit)
                {
                    critText = " (КРИТ ×2!)";
                }
                logs.Add(enemy.Name + " атакует и наносит " + finalDamage + " урона" + critText);

                if (enemy.FreezeChance > 0 && _rnd.NextDouble() < enemy.FreezeChance)
                {
                    player.IsFrozen = true;
                    logs.Add(enemy.Name + " заморозил игрока! Следующий ход пропущен");
                }
            }

            player.IsDefending = false;
            return logs;
        }
    }
}
