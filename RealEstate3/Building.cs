using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate3
{
    public class Building
    {
        public string Address { get; set; }
        public int Floors { get; set; }

        public Building(string address, int floors)
        {
            Address = address;
            Floors = floors;
        }

        public virtual string WriteDescription()
        {
            return "En byggnad på adress " + Address + ", med " + Floors + " våningar.";
        }
    }

    public class House : Building
    {
        public bool Garden { get; set; }
        public Family Family { get; set; }

        public House(string address, int floors, bool garden, Family family) : base(address, floors)
        {
            Garden = garden;
            Family = family;
        }

        public override string WriteDescription()
        {
            string result = "En villa på " + Address + ", med " + Floors + " våningar.";
            result += "Där bor familjen " + Family.Name + ", " + Family.NumberOfPeople + " personer. ";
            result += Garden == true ? "Med en fin trädgård." : "Utan trädgård.";
            return result;
        }

    }

    public class Apartment : Building
    {
        public bool  LaundryRoom { get; set; }
        public List<Family> Families { get; set; }

        public Apartment(string address, int floors, bool laundryRoom, List<Family> families) : base(address, floors)
        {
            LaundryRoom = laundryRoom;
            Families = families;
        }

        public override string WriteDescription()
        {
            string result = "Ett lägenhetshus på " + Address + ", med " + Floors + " våningar.";
            result += "Här bor " + Families.Count() + " familjer. ";
            result += "De är: ";
            foreach (Family family in Families)
            {
                result += family.Name + " med " + family.NumberOfPeople + " personer, ";
            }
            result += LaundryRoom == true ? "De har en tvättstuga." : "De saknar tvättstuga.";



            return result;
        }


    }

}
