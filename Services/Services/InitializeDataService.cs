using sport_events_manegment_project.Data;
using sport_events_manegment_project.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Service
{
    internal class InitializeDataService
    {
        InMemoryAthletRepository athleteRepository = new InMemoryAthletRepository();
        public void init()
        {
            initializeAthlets();
            
        }

        public void initializeAthlets()
        {
            Athlete athlete1 = new Athlete(1, "Jan", "Kowalski", new DateTime(2001, 5, 14), "jan.kowalski@example.com");
            Athlete athlete2 = new Athlete(2, "Anna", "Nowak", new DateTime(2003, 8, 22), "anna.nowak@example.com");
            Athlete athlete3 = new Athlete(3, "Piotr", "Wiśniewski", new DateTime(1999, 2, 10), "piotr.wisniewski@example.com");
            Athlete athlete4 = new Athlete(4, "Katarzyna", "Wójcik", new DateTime(2002, 11, 5), "katarzyna.wojcik@example.com");
            Athlete athlete5 = new Athlete(5, "Michał", "Kowalczyk", new DateTime(2000, 7, 19), "michal.kowalczyk@example.com");
            Athlete athlete6 = new Athlete(6, "Julia", "Kamińska", new DateTime(2004, 3, 27), "julia.kaminska@example.com");
            Athlete athlete7 = new Athlete(7, "Tomasz", "Lewandowski", new DateTime(1998, 9, 12), "tomasz.lewandowski@example.com");
            Athlete athlete8 = new Athlete(8, "Natalia", "Zielińska", new DateTime(2001, 1, 30), "natalia.zielinska@example.com");
            Athlete athlete9 = new Athlete(9, "Adam", "Szymański", new DateTime(2003, 6, 8), "adam.szymanski@example.com");
            Athlete athlete10 = new Athlete(10, "Maja", "Woźniak", new DateTime(2002, 12, 16), "maja.wozniak@example.com");

            athleteRepository.Save(athlete1);
            athleteRepository.Save(athlete2);
            athleteRepository.Save(athlete3);
            athleteRepository.Save(athlete4);
            athleteRepository.Save(athlete5);
            athleteRepository.Save(athlete6);
            athleteRepository.Save(athlete7);
            athleteRepository.Save(athlete8);
            athleteRepository.Save(athlete9);
            athleteRepository.Save(athlete10);


        }
    }

}
