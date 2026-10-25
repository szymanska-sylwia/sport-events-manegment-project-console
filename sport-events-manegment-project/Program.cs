using sport_events_manegment_project.Data;
using sport_events_manegment_project.Model;

Console.WriteLine("System do zarządzania wydarzeniami sportowymi");
Console.WriteLine("1 - Dodaj zawodnika");
Console.WriteLine("2 - Edytuj zawodnika");
Console.WriteLine("3 - Usuń zawodnika");
Console.WriteLine("4 - Wyświetl listę zawodników");

int choice = -1;
InMemoryAthletRepository athleteRepository = new InMemoryAthletRepository();

while (choice != 0)
{
    choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            {
                //kod do dodawania zawodnika
                Console.WriteLine("kod do dodawania zawodnika");

                Athlete athlete1 = new Athlete(123, "Jan", "Kowalski", new DateTime(2015, 11, 23), "jan-kowalski@op.pl");
                athleteRepository.Save(athlete1);
                break;
            }
            
        case 2:
            {
                //kod do edytowania zawodnika
                Console.WriteLine("kod do edytowania zawodnika");
                break;
            }

        case 3:
           { 
                //kod do usuwania zawodnika
                Console.WriteLine("kod do usuwania zawodnika");
                break;
            }
        case 4:
            {
                //kod do wyświetlania listy zawodników
                Console.WriteLine("kod do wyświetlania listy zawodników");

                List<Athlete> athlets = athleteRepository.GetAll();

                Console.WriteLine(athlets.Count);

                for (int i = 0; i < athlets.Count; i++)
                {
                    Athlete a = athlets[i];
                    Console.WriteLine(a.FirstName);
                }



                break;
            }
        default:
            {
                Console.WriteLine("Nieznana wartość. Wybierz inną");
                break;
            }
    }

}