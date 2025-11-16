using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_RPG_Game.Models
{
    internal class Actor
    {
        private string name;
        private int level;
        private string weapon;

        private int hp;
        private int damage;
        private int defense;
        private int agility;

        public Actor(string name, int level, string weapon, int hp, int damage, int defense, int agility)
        {
            this.name = name;
            this.level = level;
            this.weapon = weapon;
            this.hp = hp;
            this.damage = damage;
            this.defense = defense;
            this.agility = agility;
        }

        public int GetAttackDamage()
        {
            Random rnd = new Random();
            return rnd.Next(1,4) * (this.damage + this.level);
        }

        public int GetDefense()
        {
            Random rnd = new Random();
            return rnd.Next(1, 4) * this.defense;
        }

        public void ReceiveDamage(int incomingDamage)
        {
            if (this.hp - incomingDamage > 0)
                this.hp -= incomingDamage;
            else
                this.hp = 0;
        }
    }
}
