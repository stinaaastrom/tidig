import { MINUTES } from '$lib';
import { z } from 'zod';

// Related to time formatting
const PADDING = 2;
export const toStringMinutes = (minutes: number) => {
	const hours = Math.floor(minutes / MINUTES);
	const remainingMinutes = minutes % MINUTES;
	return `${String(hours).padStart(PADDING, '0')}:${String(remainingMinutes).padStart(PADDING, '0')}`;
};

export const toNumberMinutes = (time: string) => {
	const [hours, minutes] = time.split(':').map(Number);
	return hours * MINUTES + minutes;
};


/**
 * Formats various time inputs into a standard "HH:MM" format
 * Converts all inputs to total minutes first, then formats the output
 * 
 * @param time - Time string in one of these formats:
 *   - "H:MM" or "HH:MM" (standard time, including large values)
 *   - "H" or "HH" (hours only)
 *   - "H.M" (decimal format)
 *   - "0" (midnight)
 * @returns Formatted time string in "HH:MM" format, or empty string for invalid inputs
 */
export const formatTime = (time: string, safe=true): string => {
    const MINUTES_IN_HOUR = 60;
    const DIGIT_PADDING = 2;
    let totalMinutes = 0;
    
    // Handle standard time format "H:MM" or "HH:MM"
    if (/^\d+:\d{1,2}$/.test(time)) {
      const [hours, minutes] = time.split(':');
      totalMinutes = parseInt(hours, 10) * MINUTES_IN_HOUR + parseInt(minutes, 10);
    }
    
    // Handle hours-only format "H" or "HH"
    else if (/^\d+$/.test(time)) {
      totalMinutes = parseInt(time, 10) * MINUTES_IN_HOUR;
    }
    
    // Handle decimal format "H.M"
    else if (/^\d+\.\d+$/.test(time)) {
      const [hours, fraction] = time.split('.');
      const hoursValue = parseInt(hours, 10);
      const minutesValue = Math.round(parseFloat(`0.${fraction}`) * MINUTES_IN_HOUR);
      totalMinutes = hoursValue * MINUTES_IN_HOUR + minutesValue;
    }
    
    // Special case for "0" (midnight)
    else if (time === '0') {
      totalMinutes = 0;
    }

    else if (time === '') {
        totalMinutes = 0;
    }
    
    // Invalid input
    else if (safe) {
      return '';
    }
    else {
      throw new Error(`Invalid time format: ${time}`);
    }
    
    // Convert total minutes back to hours:minutes format
    const hours = Math.floor(totalMinutes / MINUTES_IN_HOUR);
    const minutes = totalMinutes % MINUTES_IN_HOUR;
    
    return `${String(hours).padStart(DIGIT_PADDING, '0')}:${String(minutes).padStart(DIGIT_PADDING, '0')}`;
  };