using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Address 1
        Address addr1 = new Address("100 University Blvd", "Rexburg", "ID", "USA"); 
        Address addr2 = new Address("500 Grand Ballroom Way", "Salt Lake City", "UT", "USA"); 
        Address addr3 = new Address("75 Parkside Lane", "Boise", "ID", "USA");

        // Lecture
        Lecture lecture = new Lecture(
            "AI in Modern Software Engineering",
            "A keynote lecture exploring how machine learning is reshaping developer workflows.",
            "October 15 2026",
            "7:00 PM",
            addr1,
            "Dr. Alan Turing",
            250
       );

       // Reception
       Reception reception = new Reception( 
            "Tech Networking amp; Gala", 
            "An evening of networking dinner and awards for regional software teams.", 
            "November 5 2026", 
            "6:30 PM", 
            addr2, 
            "rsvp@technetworking.org" 
        );

        // OutdoorGathering
        OutdoorGathering outdoor = new OutdoorGathering( 
            "Community Fall Festival", 
            "Family-friendly outdoor event with live music food trucks and lawn games.", 
            "October 24 2026", 
            "2:00 PM", 
            addr3, 
            "Partly cloudy 65°F with light breeze" 
        );

        // Event List
        List<Event> events = new List<Event> { lecture, reception, outdoor };

        // For Each Event Display
        int eventNumber = 1;
        foreach (Event ev in events)
        {
            Console.WriteLine($"=================================================="); 
            Console.WriteLine($" EVENT #{eventNumber++} "); 
            Console.WriteLine($"=================================================="); 

            Console.WriteLine("--- STANDARD DETAILS ---"); 
            Console.WriteLine(ev.GetStandardDetails()); 
            Console.WriteLine(); 
            
            Console.WriteLine("--- FULL DETAILS ---"); 
            Console.WriteLine(ev.GetFullDetails()); 
            Console.WriteLine(); 
            
            Console.WriteLine("--- SHORT DESCRIPTION ---"); 
            Console.WriteLine(ev.GetShortDescription()); 
            Console.WriteLine();
        }
    }
}