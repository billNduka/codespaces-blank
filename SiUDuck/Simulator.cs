public class MiniDuckSimulator 
    {
        public static void Main(string[] args) 
        {
            Console.WriteLine("Simulation start \n");        
            // 1. Mallard Duck
            Duck mallard = new MallardDuck();
            mallard.Display();
            mallard.PerformQuack();
            mallard.PerformFly();
            Console.WriteLine();

            // 2. Rubber Duck
            Duck rubber = new RubberDuck();
            rubber.Display();
            rubber.PerformQuack();
            rubber.PerformFly();
            Console.WriteLine();

            // 3. Decoy Duck
            Duck decoy = new DecoyDuck();
            decoy.Display();
            decoy.PerformQuack();
            decoy.PerformFly();
            Console.WriteLine();

            // 4. Redhead Duck
            Duck redhead = new RedheadDuck();
            redhead.Display();
            redhead.PerformQuack();
            redhead.PerformFly();
            Console.WriteLine();

            // 5. Dynamic Behavior Change Demo
            Console.WriteLine("--- Dynamic Behavior Swap Demo ---");
            Duck modelDuck = new DecoyDuck(); 
            modelDuck.Display();
            
            Console.Write("Trying to fly: ");
            modelDuck.PerformFly();
            
            Console.WriteLine("[Upgrading Decoy Duck with a rocket booster...]");
            modelDuck.FlyBehavior = new FlyRocketPowered(); // Changing behavior at runtime!
            
            Console.Write("Trying to fly now: ");
            modelDuck.PerformFly();
            
            Console.WriteLine("\n\n");
        }
    }