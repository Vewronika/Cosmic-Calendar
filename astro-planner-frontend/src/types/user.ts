export interface LocationDto {
  locationId: number;
  userId: number;
  latitude: number | null;
  longitude: number | null;
  timeZoneName: string;
}

export interface SubscriptionDto {
  subscriptionId: number;
  userId: number;
  eventId: number;
  notifyMinutesBefore: number;
  eventType: string | null;
}

export interface UserDto {
  userId: number;
  name: string;
  email: string;
  autoLocation: boolean;
  locations: LocationDto[];
  subscriptions: SubscriptionDto[];
}
