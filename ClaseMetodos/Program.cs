using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("***** JUEGO DE ARITMETICA *****");
        Console.WriteLine("--------------------------------");
        Console.WriteLine();

        Random aleatorio = new Random();

        // DIFICULTAD
        Console.WriteLine("Seleccione dificultad: ");
        Console.WriteLine("1. Fácil (1-10)");
        Console.WriteLine("2. Media (1-50)");
        Console.WriteLine("3. Difícil (1-100)");
        Console.Write("Opción: ");
        int opcion = int.Parse(Console.ReadLine());

        int dificultad = 10;
        if (opcion == 2) dificultad = 50;
        else if (opcion == 3) dificultad = 100;

        int correctas = 0;
        int incorrectas = 0;
        bool seguirJugando = true;

        while (seguirJugando)
        {
            int n1 = aleatorio.Next(1, dificultad + 1);
            int n2 = aleatorio.Next(1, dificultad + 1);
            byte operacion = (byte)aleatorio.Next(1, 5); // 1 suma, 2 resta, 3 mult, 4 div
            int respuesta = 0;

            Console.ForegroundColor = ConsoleColor.White;

            switch (operacion)
            {
                case 1:
                    Console.WriteLine($"\n¿Cuanto es {n1} + {n2} ?");
                    respuesta = n1 + n2;
                    break;
                case 2:
                    Console.WriteLine($"\n¿Cuanto es {n1} - {n2} ?");
                    respuesta = n1 - n2;
                    break;
                case 3:
                    Console.WriteLine($"\n¿Cuanto es {n1} * {n2} ?");
                    respuesta = n1 * n2;
                    break;
                case 4:
                    // Evitar división entre 0
                    while (n2 == 0) n2 = aleatorio.Next(1, dificultad + 1);
                    Console.WriteLine($"\n¿Cuanto es {n1} / {n2} ? (solo parte entera)");
                    respuesta = n1 / n2;
                    break;
            }

            // Intentos permitidos
            int intentos = 3;
            bool acierto = false;

            while (intentos > 0 && !acierto)
            {
                Console.Write("Digite la respuesta: ");
                int resultado;
                bool esNumero = int.TryParse(Console.ReadLine(), out resultado);

                if (!esNumero)
                {
                    Console.WriteLine("Debe digitar un numero válido.");
                    continue;
                }

                if (resultado == respuesta)
                {
                    Console.WriteLine("¡Correcto!");
                    correctas++;
                    acierto = true;
                }
                else
                {
                    intentos--;
                    if (intentos > 0)
                        Console.WriteLine($"Incorrecto. Te quedan {intentos} intentos.");
                    else
                        Console.WriteLine($"Incorrecto. La respuesta era {respuesta}.");
                }
            }

            if (!acierto) incorrectas++;

            // Mostrar puntuación actual
            Console.WriteLine($"\nPUNTUACIÓN: Correctas = {correctas} | Incorrectas = {incorrectas}");

            // Preguntar si quiere seguir
            Console.Write("\n¿Quieres jugar otra ronda? (s/n): ");
            string jugarDeNuevo = Console.ReadLine().ToLower();
            seguirJugando = (jugarDeNuevo == "s");
        }
        Console.WriteLine("\nGracias por jugar. Tu puntuación final:");
        Console.WriteLine($"Correctas: {correctas}");
        Console.WriteLine($"Incorrectas: {incorrectas}");
    }
}
