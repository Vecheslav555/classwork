//Задание 2
using System;

abstract class Character
{
    public string Name;
    public int Health;
    public int MaxHealth;
    public int Damage;
}

class Warrior : Character { }
class Mage : Character { }


class MyCode
{
    static void Main()
    {
        //--------------------------------------------------
        //Значения
        Warrior warrior = new Warrior
        {
            Name = "Warrior",
            Health = Random.Shared.Next(25, 75),
            Damage = Random.Shared.Next(10, 20),
        };
        warrior.MaxHealth = warrior.Health;

        Mage mage = new Mage
        {
            Name = "Mage",
            Health = Random.Shared.Next(25, 75),
            Damage = Random.Shared.Next(10, 20)
        };
        mage.MaxHealth = mage.Health;

        //--------------------------------------------------
        //Вывод информации
        Console.WriteLine("Имя воина: " + warrior.Name);
        Console.WriteLine("Имя мага: " + mage.Name);
        Console.WriteLine("Количество здоворья у " + warrior.Name + ": " + warrior.Health);
        Console.WriteLine("Количество здоворья у " + mage.Name + ": " + mage.Health);
        Console.WriteLine("Урон у " + warrior.Name + ": " + warrior.Damage);
        Console.WriteLine("Урон у " + mage.Name + ": " + mage.Damage);

        //--------------------------------------------------
        //Сообщение о начале битвы
        Console.WriteLine("\nСейчас начнётся битва!\n");

        //--------------------------------------------------
        //Цикл атак
        while (warrior.Health > 0 && mage.Health > 0)
        {
            //--------------------------------------------------
            //Удар персонажа 1 с вероятностью 50% на x2 урон
            if (Random.Shared.Next(2) == 0)
            {
                warrior.Damage = warrior.Damage * 2;
                Console.WriteLine("Урон воина при x2 перед ударом: " + warrior.Damage);
                mage.Health = mage.Health - warrior.Damage;
                Console.WriteLine("Здоровье мага: " + mage.Health);
                warrior.Damage = warrior.Damage / 2;
                Console.WriteLine("Урон воина при x2 после удара: " + warrior.Damage + "\n");
            }
            else
            {
                Console.WriteLine("Урон воина при x1: " + warrior.Damage);
                mage.Health = mage.Health - warrior.Damage;
                Console.WriteLine("Здоровье мага: " + mage.Health + "\n");
            }

            //--------------------------------------------------
            //Лечение персонажа 2 с вероятностью 50%

            //--------------------------------------------------
            //Проверка здоровья мага
            if (mage.Health <= 0)
            {
                break;
            }
            else
            {

                if (Random.Shared.Next(2) == 0)
                {
                    if (mage.Health < warrior.MaxHealth / 2)
                    {
                        Console.WriteLine("Здоровье мага до хила: " + mage.Health);
                        mage.Health = mage.Health + Random.Shared.Next(12, 37);
                        Console.WriteLine("Здоровте мага после хила: " + mage.Health + "\n");
                    }
                    else
                    {
                        Console.WriteLine("Исцеления не было\n");
                    }
                }

                Console.WriteLine("Здоровье воина перед уроном от мага: " + warrior.Health);
                warrior.Health = warrior.Health - mage.Damage;
                Console.WriteLine("Здоровье воина после урона от мага: " + warrior.Health + "\n");
            }
        }

        //--------------------------------------------------
        //Выбор победителя
        if (warrior.Health <= 0 && mage.Health <= 0)
        {
            //--------------------------------------------------
            //Ничья
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(warrior.Name + " пронзил противника прямо в сердце, однако " + mage.Name + " смертельно ранил ответно!");
            Console.WriteLine("--------------------------------------------------\n");
        }
        else
        {
            //--------------------------------------------------
            //Вывод победителя героя
            if (mage.Health <= 0)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("Победил " + warrior.Name);
                int points = Random.Shared.Next(10, 175);
                Console.WriteLine(warrior.Name + " получает " + points + " очков");
                if (points > 100)
                {
                    Console.WriteLine("Успех! У " + warrior.Name + " новый уровень!");
                }
                else Console.WriteLine(warrior.Name + " не получает новый уровень");
                Console.WriteLine("--------------------------------------------------\n");
            }

            //--------------------------------------------------
            //Вывод победителя монстра
            if (warrior.Health <= 0)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("Победил " + mage.Name);
                int points = Random.Shared.Next(10, 175);
                Console.WriteLine(mage.Name + " получает " + points + " очков");
                if (points > 100)
                {
                    Console.WriteLine("Успех! У " + mage.Name + " новый уровень!");
                }
                else Console.WriteLine(mage.Name + " не получает новый уровень");
                Console.WriteLine("--------------------------------------------------\n");
            }
        }

    }
}