/**
 * Utility functions for date/time handling
 * Ensures consistent datetime formatting across the application
 */

/**
 * Converts a Date object to a local datetime string in format: YYYY-MM-DDTHH:mm:ss
 * This preserves the local time without timezone conversion
 * @param date - The date to convert
 * @returns Local datetime string (e.g., "2026-01-01T09:00:00")
 */
export function toLocalDateTimeString(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  const hours = String(date.getHours()).padStart(2, '0');
  const minutes = String(date.getMinutes()).padStart(2, '0');
  const seconds = String(date.getSeconds()).padStart(2, '0');
  return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}`;
}

/**
 * Converts a Date object to a local date string in format: YYYY-MM-DD
 * @param date - The date to convert
 * @returns Local date string (e.g., "2026-01-01")
 */
export function toLocalDateString(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}
