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
            builder.HasKey(s => s.SubscriptionId);

            builder.HasOne(s => s.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(s => s.UserId);

            builder.HasOne(s => s.Event)
                .WithMany(e => e.Subscriptions)
                .HasForeignKey(s => s.EventId);
                

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Subscription_EventOrEventType",
                "([EventId] IS NOT NULL AND [EventType] IS NULL) OR ([EventId] IS NULL AND [EventType] IS NOT NULL)"
            ));
        }

    }
}
