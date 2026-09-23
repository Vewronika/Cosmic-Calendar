export interface SpaceObjectDto {
  spaceObjectId: number;
  spaceObjectName: string;
  objectType: string;
  magnitude: number | null;
  diameter: number | null;
  mass: number | null;
  rightAscension: number | null;
  declination: number | null;
}

export interface EventObjectDto {
  eventObjectId: number;
  eventId: number;
  spaceObjectId: number;
  spaceObjectName: string | null;
  azimuthAtPeak: number | null;
  altitudeAtPeak: number | null;
  magnitudeAtPeak: number | null;
}

export interface EventDto {
  eventId: number;
  name: string;
  description: string | null;
  eventType: string;
  startTime: string;
  endTime: string | null;
  peakTime: string | null;
  eventObjects: EventObjectDto[];
}
