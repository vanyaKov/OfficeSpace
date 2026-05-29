import type { ResourceType } from '../types';

const labels: Record<string, string> = {
  '0': 'Рабочее место',
  '1': 'Переговорная',
  '2': 'Устройство',
  Desk: 'Рабочее место',
  MeetingRoom: 'Переговорная',
  Device: 'Устройство',
};

export function formatResourceType(type: ResourceType | number): string {
  return labels[String(type)] ?? String(type);
}
