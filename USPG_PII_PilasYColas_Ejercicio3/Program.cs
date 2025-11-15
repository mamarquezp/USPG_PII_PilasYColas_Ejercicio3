using USPG_PII_PilasYColas_Ejercicio3;
using USPG_PII_PilasYColas_Ejercicio3.Deque;

namespace USPG_PII_PilasYColas_Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Gestión Dual de Tareas (Deque) ---");
            var taskDeque = new LinkedDeque<Tarea>();

            Console.WriteLine("\nInsertando 8 tareas (Requerimiento 2)...");

            Console.Write("Insertando Normal (Rear): 'Revisar email'");
            taskDeque.InsertRear(new Tarea("Revisar email", Prioridad.Normal, 30));
            taskDeque.Dump();

            Console.Write("Insertando Alta (Front): 'Fix bug crítico BD'");
            taskDeque.InsertFront(new Tarea("Fix bug crítico BD", Prioridad.Alta, 120));
            taskDeque.Dump();

            Console.Write("Insertando Alta (Front): 'Llamar a cliente X'");
            taskDeque.InsertFront(new Tarea("Llamar a cliente X", Prioridad.Alta, 15));
            taskDeque.Dump();

            Console.Write("Insertando Normal (Rear): 'Documentar API'");
            taskDeque.InsertRear(new Tarea("Documentar API", Prioridad.Normal, 60));
            taskDeque.Dump();

            Console.Write("Insertando Normal (Rear): 'Actualizar equipo'");
            taskDeque.InsertRear(new Tarea("Actualizar equipo", Prioridad.Normal, 45));
            taskDeque.Dump();

            Console.Write("Insertando Alta (Front): 'Servidor caído'");
            taskDeque.InsertFront(new Tarea("Servidor caído", Prioridad.Alta, 90));
            taskDeque.Dump();

            Console.Write("Insertando Normal (Rear): 'Planificar sprint'");
            taskDeque.InsertRear(new Tarea("Planificar sprint", Prioridad.Normal, 60));
            taskDeque.Dump();

            Console.Write("Insertando Alta (Front): 'Revisar logs de seguridad'");
            taskDeque.InsertFront(new Tarea("Revisar logs de seguridad", Prioridad.Alta, 30));
            taskDeque.Dump();

            Console.WriteLine("\nAtendiendo 3 tareas (DeleteFront)...");

            Console.WriteLine($"Atendida: {taskDeque.DeleteFront()}");
            taskDeque.Dump();

            Console.WriteLine($"Atendida: {taskDeque.DeleteFront()}");
            taskDeque.Dump();

            Console.WriteLine($"Atendida: {taskDeque.DeleteFront()}");
            taskDeque.Dump();

            Console.WriteLine($"\nTotal tareas pendientes: {taskDeque.Count}");
        }
    }
}