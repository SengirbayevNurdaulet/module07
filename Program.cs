using System;
using System.Collections.Generic;

interface ICommand
{
    void Execute();
    void Undo();
}

class Light
{
    public void On() => Console.WriteLine("Свет включен");
    public void Off() => Console.WriteLine("Свет выключен");
}

class Door
{
    public void Open() => Console.WriteLine("Дверь открыта");
    public void Close() => Console.WriteLine("Дверь закрыта");
}

class Thermostat
{
    int temp = 20;

    public void Increase()
    {
        temp++;
        Console.WriteLine("Температура: " + temp);
    }

    public void Decrease()
    {
        temp--;
        Console.WriteLine("Температура: " + temp);
    }
}

class TV
{
    public void On() => Console.WriteLine("Телевизор включен");
    public void Off() => Console.WriteLine("Телевизор выключен");
}

class LightOnCommand : ICommand
{
    Light light;
    public LightOnCommand(Light l) { light = l; }

    public void Execute() => light.On();
    public void Undo() => light.Off();
}

class LightOffCommand : ICommand
{
    Light light;
    public LightOffCommand(Light l) { light = l; }

    public void Execute() => light.Off();
    public void Undo() => light.On();
}

class DoorOpenCommand : ICommand
{
    Door door;
    public DoorOpenCommand(Door d) { door = d; }

    public void Execute() => door.Open();
    public void Undo() => door.Close();
}

class DoorCloseCommand : ICommand
{
    Door door;
    public DoorCloseCommand(Door d) { door = d; }

    public void Execute() => door.Close();
    public void Undo() => door.Open();
}

class TempUpCommand : ICommand
{
    Thermostat t;
    public TempUpCommand(Thermostat t1) { t = t1; }

    public void Execute() => t.Increase();
    public void Undo() => t.Decrease();
}

class TempDownCommand : ICommand
{
    Thermostat t;
    public TempDownCommand(Thermostat t1) { t = t1; }

    public void Execute() => t.Decrease();
    public void Undo() => t.Increase();
}

class TVOnCommand : ICommand
{
    TV tv;
    public TVOnCommand(TV t) { tv = t; }

    public void Execute() => tv.On();
    public void Undo() => tv.Off();
}

class TVOffCommand : ICommand
{
    TV tv;
    public TVOffCommand(TV t) { tv = t; }

    public void Execute() => tv.Off();
    public void Undo() => tv.On();
}

class RemoteControl
{
    Stack<ICommand> history = new Stack<ICommand>();

    public void Press(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public void Undo()
    {
        if (history.Count > 0)
        {
            ICommand cmd = history.Pop();
            cmd.Undo();
        }
        else
        {
            Console.WriteLine("Нет команд для отмены!");
        }
    }
}

class Program
{
    static void Main()
    {
        Light light = new Light();
        Door door = new Door();
        Thermostat thermo = new Thermostat();
        TV tv = new TV();

        RemoteControl remote = new RemoteControl();

        while (true)
        {
            Console.WriteLine("\n===== Умный дом =====");
            Console.WriteLine("1 Включить свет");
            Console.WriteLine("2 Выключить свет");
            Console.WriteLine("3 Открыть дверь");
            Console.WriteLine("4 Закрыть дверь");
            Console.WriteLine("5 Увеличить температуру");
            Console.WriteLine("6 Уменьшить температуру");
            Console.WriteLine("7 Включить TV");
            Console.WriteLine("8 Выключить TV");
            Console.WriteLine("9 Отменить команду");
            Console.WriteLine("0 Выход");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    remote.Press(new LightOnCommand(light));
                    break;

                case "2":
                    remote.Press(new LightOffCommand(light));
                    break;

                case "3":
                    remote.Press(new DoorOpenCommand(door));
                    break;

                case "4":
                    remote.Press(new DoorCloseCommand(door));
                    break;

                case "5":
                    remote.Press(new TempUpCommand(thermo));
                    break;

                case "6":
                    remote.Press(new TempDownCommand(thermo));
                    break;

                case "7":
                    remote.Press(new TVOnCommand(tv));
                    break;

                case "8":
                    remote.Press(new TVOffCommand(tv));
                    break;

                case "9":
                    remote.Undo();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
        }
    }
}