using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AstroPlanner.Domain;

namespace AstroPlanner.Infrastructure.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {

        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.HasKey(s => s.SubscriptionID);

            builder.HasOne(s => s.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(s => s.UserID);

            builder.HasOne(s => s.Event)
                .WithMany(e => e.Subscriptions)
                .HasForeignKey(s => s.EventID);
                

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Subscription_EventOrEventType",
                "([EventID] IS NOT NULL AND [EventType] IS NULL) OR ([EventID] IS NULL AND [EventType] IS NOT NULL)"
            ));
        }

    }
}
