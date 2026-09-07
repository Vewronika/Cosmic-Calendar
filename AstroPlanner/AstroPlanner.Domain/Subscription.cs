using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class Subscription
    {
        public Guid SubscriptionID { get; set; } = Guid.CreateVersion7();
        public Guid UserID { get; set; }
        public User? User { get; set; }
        public Guid? EventID { get; set; }
        public Event? Event { get; set; }
        public int NotifyMinutesBefore { get; set; }
        public EventTypes? EventType { get; set; } 
    }


    public enum EventTypes
    {
        MeteorShower,
        LunarEclipse,
        SolarEclipse,
        PlanetaryAlignment,
        CometAppearance,
        Supernova,
        Conjunction,
        Occultation,
        Transit,
        Equinox,
        Solstice,
        LunarPhase,
    }
}
