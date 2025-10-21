using System;

namespace SOLID_ISP.WorkerExample
{
    // ❌ BAD: Fat interface forcing unnecessary methods
    namespace BadExample
    {
        public interface IWorker
        {
            void Work();
            void Eat();
            void Sleep();
            void TakeBreak();
        }

        public class HumanWorker : IWorker
        {
            public void Work()
            {
                Console.WriteLine("  → Human working on tasks...");
            }

            public void Eat()
            {
                Console.WriteLine("  → Human eating lunch...");
            }

            public void Sleep()
            {
                Console.WriteLine("  → Human sleeping at night...");
            }

            public void TakeBreak()
            {
                Console.WriteLine("  → Human taking a coffee break...");
            }
        }

        // ISP VIOLATION: Robot forced to implement methods it doesn't use
        public class Robot : IWorker
        {
            public void Work()
            {
                Console.WriteLine("  → Robot working 24/7...");
            }

            // Robots don't eat, sleep, or take breaks!
            public void Eat()
            {
                throw new NotImplementedException("Robots don't eat!");
            }

            public void Sleep()
            {
                throw new NotImplementedException("Robots don't sleep!");
            }

            public void TakeBreak()
            {
                throw new NotImplementedException("Robots don't take breaks!");
            }
        }
    }

    // ✅ GOOD: Segregated interfaces based on capabilities
    namespace GoodExample
    {
        public interface IWorkable
        {
            void Work();
        }

        public interface IEatable
        {
            void Eat();
        }

        public interface ISleepable
        {
            void Sleep();
        }

        public interface IBreakable
        {
            void TakeBreak();
        }

        // Human implements all interfaces
        public class HumanWorker : IWorkable, IEatable, ISleepable, IBreakable
        {
            public void Work()
            {
                Console.WriteLine("  → Human working on tasks...");
            }

            public void Eat()
            {
                Console.WriteLine("  → Human eating lunch...");
            }

            public void Sleep()
            {
                Console.WriteLine("  → Human sleeping at night...");
            }

            public void TakeBreak()
            {
                Console.WriteLine("  → Human taking a coffee break...");
            }
        }

        // Robot only implements IWorkable
        public class Robot : IWorkable
        {
            public void Work()
            {
                Console.WriteLine("  → Robot working 24/7 without breaks...");
            }
        }

        // Manager for managing work tasks
        public class WorkManager
        {
            public void AssignWork(IWorkable worker)
            {
                Console.WriteLine("\n  Assigning work...");
                worker.Work();
            }

            public void ScheduleBreak(IBreakable worker)
            {
                Console.WriteLine("\n  Scheduling break...");
                worker.TakeBreak();
            }
        }
    }

    public static class WorkerDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Fat Interface:");
            Console.WriteLine("All workers forced to implement all methods\n");

            BadExample.IWorker human = new BadExample.HumanWorker();
            Console.WriteLine("Human worker:");
            human.Work();
            human.Eat();

            BadExample.IWorker robot = new BadExample.Robot();
            Console.WriteLine("\nRobot worker:");
            robot.Work();

            try
            {
                robot.Eat(); // Will throw exception!
            }
            catch (NotImplementedException ex)
            {
                Console.WriteLine($"  ❌ ERROR: {ex.Message}");
            }

            Console.WriteLine("\n⚠️  Problem: Robot forced to implement methods it can't use!");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - Segregated Interfaces:");
            Console.WriteLine("Workers only implement what they can do\n");

            var human = new GoodExample.HumanWorker();
            var robot = new GoodExample.Robot();
            var manager = new GoodExample.WorkManager();

            Console.WriteLine("Human worker (implements all interfaces):");
            manager.AssignWork(human);
            manager.ScheduleBreak(human);

            Console.WriteLine("\nRobot worker (implements only IWorkable):");
            manager.AssignWork(robot);
            // Can't call ScheduleBreak(robot) - robot doesn't implement IBreakable

            Console.WriteLine("\n✓ No forced implementations! Each worker implements only what it needs.");
        }
    }
}
