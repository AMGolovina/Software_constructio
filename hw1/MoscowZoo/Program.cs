namespace MoscowZoo;

class Program
    {
        static void Main(string[] args)
        {
            // Просто что-то.
            
            IVeterinaryClinic clinic = new VeterinaryClinic();

            IZoo zoo = new Zoo(clinic);
            
            Console.WriteLine("Попытка добавить здорового тигра...");
            var healthyTiger = new Tiger(1, 15) { IsHealthy = true };
            if (zoo.AddAnimal(healthyTiger))
            {
                Console.WriteLine("Тигр успешно добавлен.");
            }

            Console.WriteLine("Попытка добавить больного волка...");
            var unhealthyWolf = new Wolf(2, 8) { IsHealthy = false };
            if (!zoo.AddAnimal(unhealthyWolf))
            {
                Console.WriteLine("Волк не прошел проверку здоровья и был отклонен.");
            }

            Console.WriteLine($"Общее суточное потребление еды в зоопарке: {zoo.CalculateTotalFood()} кг.");
        }
    }
