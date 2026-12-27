export interface Location {
  locationId: number;
  userId: number;
  latitude: number | null;
  longitude: number | null;
  timeZoneName: string;
}

export interface Subscription {
  subscriptionId: number;
  userId: number;
  eventId: number;
  notifyMinutesBefore: number;
  eventType: string | null;
}

export interface User {
  userId: number;
  name: string;
  email: string;
  autoLocation: boolean;
  locations: Location[];
  subscriptions: Subscription[];
}
