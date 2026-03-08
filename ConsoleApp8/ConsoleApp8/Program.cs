using System;
using System.Collections.Generic;

namespace PatternsModule7
{

    // ================= COMMAND =================

    interface ICommand
    {
        void Execute();
        void Undo();
    }

    class Light
    {
        public void On() => Console.WriteLine("Light ON");
        public void Off() => Console.WriteLine("Light OFF");
    }

    class Door
    {
        public void Open() => Console.WriteLine("Door OPEN");
        public void Close() => Console.WriteLine("Door CLOSE");
    }

    class Thermostat
    {
        public void Increase() => Console.WriteLine("Temperature Increased");
        public void Decrease() => Console.WriteLine("Temperature Decreased");
    }

    class LightOnCommand : ICommand
    {
        Light light;

        public LightOnCommand(Light light)
        {
            this.light = light;
        }

        public void Execute()
        {
            light.On();
        }

        public void Undo()
        {
            light.Off();
        }
    }

    class DoorOpenCommand : ICommand
    {
        Door door;

        public DoorOpenCommand(Door door)
        {
            this.door = door;
        }

        public void Execute()
        {
            door.Open();
        }

        public void Undo()
        {
            door.Close();
        }
    }

    class TempUpCommand : ICommand
    {
        Thermostat thermostat;

        public TempUpCommand(Thermostat thermostat)
        {
            this.thermostat = thermostat;
        }

        public void Execute()
        {
            thermostat.Increase();
        }

        public void Undo()
        {
            thermostat.Decrease();
        }
    }

    class Invoker
    {
        Stack<ICommand> history = new Stack<ICommand>();

        public void Run(ICommand command)
        {
            command.Execute();
            history.Push(command);
        }

        public void Undo()
        {
            if (history.Count > 0)
            {
                ICommand command = history.Pop();
                command.Undo();
            }
            else
            {
                Console.WriteLine("Nothing to undo");
            }
        }
    }


    // ================= TEMPLATE METHOD =================

    abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();

            if (CustomerWantsCondiments())
            {
                AddCondiments();
            }
        }

        void BoilWater()
        {
            Console.WriteLine("Boiling water");
        }

        void PourInCup()
        {
            Console.WriteLine("Pouring into cup");
        }

        protected abstract void Brew();
        protected abstract void AddCondiments();

        protected virtual bool CustomerWantsCondiments()
        {
            return true;
        }
    }

    class Tea : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Steeping the tea");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Adding lemon");
        }
    }

    class Coffee : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Brewing coffee");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Adding sugar and milk");
        }
    }


    // ================= MEDIATOR =================

    interface IMediator
    {
        void SendMessage(string message, User user);
    }

    class ChatRoom : IMediator
    {
        List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public void SendMessage(string message, User sender)
        {
            foreach (var user in users)
            {
                if (user != sender)
                {
                    user.Receive(message, sender.Name);
                }
            }
        }
    }

    class User
    {
        IMediator mediator;
        public string Name;

        public User(IMediator mediator, string name)
        {
            this.mediator = mediator;
            Name = name;
        }

        public void Send(string message)
        {
            mediator.SendMessage(message, this);
        }

        public void Receive(string message, string sender)
        {
            Console.WriteLine(sender + ": " + message);
        }
    }


    // ================= MAIN =================

    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("=== COMMAND PATTERN ===");

            Light light = new Light();
            Door door = new Door();
            Thermostat thermostat = new Thermostat();

            Invoker remote = new Invoker();

            remote.Run(new LightOnCommand(light));
            remote.Run(new DoorOpenCommand(door));
            remote.Run(new TempUpCommand(thermostat));

            remote.Undo();


            Console.WriteLine("\n=== TEMPLATE METHOD PATTERN ===");

            Beverage tea = new Tea();
            tea.PrepareRecipe();

            Beverage coffee = new Coffee();
            coffee.PrepareRecipe();


            Console.WriteLine("\n=== MEDIATOR PATTERN ===");

            ChatRoom chat = new ChatRoom();

            User user1 = new User(chat, "Alice");
            User user2 = new User(chat, "Bob");
            User user3 = new User(chat, "Charlie");

            chat.AddUser(user1);
            chat.AddUser(user2);
            chat.AddUser(user3);

            user1.Send("Hello everyone!");
            user2.Send("Hi Alice!");
        }
    }

}