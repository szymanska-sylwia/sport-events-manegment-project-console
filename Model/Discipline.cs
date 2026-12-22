using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace sport_events_manegment_project.Model
{
    internal class Discipline
    {
        private int _id;
        private string? _name;

        public Discipline() : this(0, string.Empty) { }
        public Discipline(int id, string? name)
        {
            _id = id;
            _name = name;
        }


        public int Id { get { return _id; } set { _id = value; } }
        public string? Name { get { return _name; }set { _name = value; } }


    }
}
