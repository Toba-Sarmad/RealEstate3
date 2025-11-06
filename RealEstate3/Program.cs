namespace RealEstate3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Building> buildings = new List<Building>();

            buildings.Add(new Building("Storgatan 25", 2));

            // Skapar villa med en familj
            Family family1 = new Family("Nilsson", 2);
            buildings.Add(new House("Tvärgatan 9", 1, true, family1));

            // Skapar villa med en familj
            Family family5 = new Family("Gren", 3);
            buildings.Add(new House("Ekbacken 64", 2, false, family5));



            // Skapa ett lägenhetshus med flera familjer
            Family family2 = new Family("Andersson", 3);
            Family family3 = new Family("Berg", 2);
            List<Family> families1 = new List<Family>();
            families1.Add(family2);
            families1.Add(family3);
            buildings.Add(new Apartment("Långgatan 33", 4, true, families1));


            // Skapat ett lägenhetshus till
            Family family6 = new Family("Engström", 2);
            Family family7 = new Family("Ahl", 5);
            List<Family> families2 = new List<Family>();
            families2.Add(family6);
            families2.Add(family7);
            buildings.Add(new Apartment("Bergsmarksvägen 9", 25, false, families2));





            foreach (Building building in buildings)
            {
                Console.WriteLine(building.WriteDescription());
            }
        }
    }
}
