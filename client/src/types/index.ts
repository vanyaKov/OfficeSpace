export type ResourceType = 'Desk' | 'MeetingRoom' | 'Device';

export interface UserDto {
  id: string;
  email: string;
  fullName: string;
  roles: string[];
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  user: UserDto;
}

export interface ResourceDto {
  id: string;
  name: string;
  description?: string;
  type: ResourceType;
  isActive: boolean;
  officeId: string;
  officeName: string;
}

export interface OfficeDto {
  id: string;
  name: string;
  address: string;
  floor: number;
}

export interface BookingDto {
  id: string;
  userId: string;
  userFullName: string;
  resourceId: string;
  resourceName: string;
  resourceType: string;
  startUtc: string;
  endUtc: string;
  notes?: string;
  isCancelled: boolean;
}
