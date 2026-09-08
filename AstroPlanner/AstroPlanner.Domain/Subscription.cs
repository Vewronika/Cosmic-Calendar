using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Domain
{
    public class Subscription
    {
        public ulong SubscriptionID { get; set; }
        public ulong UserID { get; set; }
        public User? User { get; set; }
        public ulong? EventID { get; set; }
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
