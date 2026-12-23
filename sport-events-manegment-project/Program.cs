using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Model.Exceptions;
using sport_events_manegment_project.Model;
using sport_events_manegment_project.Services;

//AthleteService athleteService = new();

//int choice = -1;

//Console.WriteLine("System do zarządzania wydarzeniami sportowymi");

//while (choice != 0)
//{
//    Console.WriteLine("\nMENU GŁÓWNE\n");
//    Console.WriteLine("1 - Zarządzanie zawodnikami");
//    Console.WriteLine("2 - Zarządzanie dyscyplinami");
//    Console.WriteLine("3 - Zarządzanie wydarzeniami");
//    Console.WriteLine("0 - Wyjście\n");

//    choice = int.Parse(Console.ReadLine());

//    switch (choice)
//    {
//        case 0:
//            {
//                Console.WriteLine("Zapraszamy ponownie");
//                break;
//            }
//        case 1:
//            {
//                ManageAthletsMenu();
//                break;
//            }

//        case 2:
//            {
//                ManageDisciplineMenu();
//                break;
//            }

//        case 3:
//           {
//                ManageEventsMenu();
//                break;
//            }

//        default:
//            {
//                Console.WriteLine("Nieznana wartość. Wybierz inną");
//                break;
//            }
//    }



//}

//void ManageAthletsMenu()
//{
//    int choice = -1;
//    while (choice != 0)
//    {
//        Console.WriteLine("\nMENU ZARZĄDZANIA ZAWODNIKAMI\n");
//        Console.WriteLine("1 - Dodaj zawodnika");
//        Console.WriteLine("2 - Wyświetl zawodników");
//        Console.WriteLine("3 - Edytuj zawodnika");
//        Console.WriteLine("0 - Cofnij\n");

//        choice = int.Parse(Console.ReadLine());

//        switch (choice)
//        {
//            case 0:
//                {
//                    break;
//                }
//            case 1:
//                {
//                    Console.WriteLine("\nDODAWANIE ZAWODNIKA\n");

//                    Console.WriteLine("Podaj imie zawodnika:");
//                    string firstName = Console.ReadLine();
//                    Console.WriteLine("Podaj nazwisko zawodnika");
//                    string lastName = Console.ReadLine();
//                    Console.WriteLine("Podaj datę urodzenia zawodnika (format: MM.DD.YYYY)");
//                    DateTime birthDate = DateTime.Parse(Console.ReadLine());
//                    Console.WriteLine("Podaj email zawodnika (format: *@domena.*");
//                    string email = Console.ReadLine();

//                    AthleteDto athleteDto = new(firstName, lastName, birthDate, email);
//                    athleteService.AddAthlete(athleteDto);
//                    break;
//                }
//            case 2:
//                {
//                    Console.WriteLine("\nLISTA ZAWODNIKÓW\n");
//                    break;
//                }
//            case 3:
//                {
//                    Console.WriteLine("\nEDYCJA ZAWODNIKA\n");
//                    break;
//                }
//            case 4:
//                {
//                    Console.WriteLine("\nUSUWANIE ZAWODNIKA\n");
//                    break;
//                }
//            default:
//                {
//                    Console.WriteLine("Nieznana wartość. Wybierz inną");
//                    break;
//                }
//        }
//    }
//}


//void ManageDisciplineMenu()
//{
//    int choice = -1;
//    while (choice != 0)
//    {
//        Console.WriteLine("\nMENU ZARZĄDZANIA DYSCYPLINAMI\n");
//        Console.WriteLine("1 - Dodaj dyscyplinę");
//        Console.WriteLine("2 - Wyświetl dyscypliny");
//        Console.WriteLine("3 - Edytuj dyscyplinę");
//        Console.WriteLine("0 - Cofnij\n");

//        choice = int.Parse(Console.ReadLine());

//        switch (choice)
//        {
//            case 0:
//                {
//                    break;
//                }
//            case 1:
//                {
//                    Console.WriteLine("\nDODAWANIE DYSCYPLINY\n");
//                    break;
//                }
//            case 2:
//                {
//                    Console.WriteLine("\nLISTA DYSCYPLIN\n");
//                    break;
//                }
//            case 3:
//                {
//                    Console.WriteLine("\nEDYCJA DYSCYPLINY\n");
//                    break;
//                }
//            case 4:
//                {
//                    Console.WriteLine("\nUSUWANIE DYSCYPLINY\n");
//                    break;
//                }
//            default:
//                {
//                    Console.WriteLine("Nieznana wartość. Wybierz inną");
//                    break;
//                }
//        }
//    }
//}

//void ManageEventsMenu()
//{
//    int choice = -1;
//    while (choice != 0)
//    {
//        Console.WriteLine("\nMENU ZARZĄDZANIA WYDARZENIAMI\n");
//        Console.WriteLine("1 - Dodaj wydarzenie");
//        Console.WriteLine("2 - Wyświetl wydarzenia");
//        Console.WriteLine("3 - Edytuj wydarzenie");
//        Console.WriteLine("0 - Cofnij\n");

//        choice = int.Parse(Console.ReadLine());

//        switch (choice)
//        {
//            case 0:
//                {
//                    break;
//                }
//            case 1:
//                {
//                    Console.WriteLine("\nDODAWANIE WYDARZENIA\n");
//                    break;
//                }
//            case 2:
//                {
//                    Console.WriteLine("\nLISTA WYDARZEŃ\n");
//                    break;
//                }
//            case 3:
//                {
//                    Console.WriteLine("\nEDYCJA WYDARZENIA\n");
//                    break;
//                }
//            case 4:
//                {
//                    Console.WriteLine("\nUSUWANIE WYDARZENIA\n");
//                    break;
//                }
//            case 5:
//                {
//                    ManageEventsRegistrationMenu();
//                    break;
//                }

//            default:
//                {
//                    Console.WriteLine("Nieznana wartość. Wybierz inną");
//                    break;
//                }
//        }
//    }
//}


//void ManageEventsRegistrationMenu()
//{
//    int choice = -1;
//    while (choice != 0)
//    {
//        Console.WriteLine("\nMENU ZARZĄDZANIA ZAPISAMI NA WYDARZENIA\n");
//        Console.WriteLine("1 - Zapisz zawodnika na wydarzenie");
//        Console.WriteLine("2 - Sprawdź ilość miejsc");
//        Console.WriteLine("3 - Wyświetl odbyte wydarzenia");
//        Console.WriteLine("4 - Wyświetl nadchodzące wydarzenia");
//        Console.WriteLine("0 - Cofnij\n");

//        choice = int.Parse(Console.ReadLine());

//        switch (choice)
//        {
//            case 0:
//                {
//                    break;
//                }
//            case 1:
//                {
//                    Console.WriteLine("\nZAPISANIE ZAWODNIKA NA WYDARZENIE\n");
//                    break;
//                }
//            case 2:
//                {
//                    Console.WriteLine("\nLICZBA MIEJSC NA WYDAREZNIE... \n");
//                    break;
//                }
//            case 3:
//                {
//                    Console.WriteLine("\nODBYTE WYDARZENIA\n");
//                    break;
//                }
//            case 4:
//                {
//                    Console.WriteLine("\nNADCHODZĄCE WYDARZENIA\n");
//                    break;
//                }
//            default:
//                {
//                    Console.WriteLine("Nieznana wartość. Wybierz inną");
//                    break;
//                }
//        }
//    }
//}

Console.WriteLine("Start");