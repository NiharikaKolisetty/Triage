import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/** Same rules as the backend (AuthConstants.ValidationPatterns). */
export const GMAIL_PATTERN = /^(?!\.)(?!.*\.\.)[a-zA-Z0-9._%+-]+(?<!\.)@gmail\.com$/;
export const STRONG_PASSWORD_PATTERN = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,100}$/;
export const RESET_TOKEN_PATTERN = /^[0-9a-fA-F]{64}$/;

export const GMAIL_ERROR =
  'Enter a valid @gmail.com address without leading, trailing, or consecutive dots.';
export const STRONG_PASSWORD_ERROR =
  'At least 8 characters with an uppercase letter, a lowercase letter, a digit, and a special character.';

/** Group-level validator: the two named controls must hold the same value. */
export function fieldsMatch(firstKey: string, secondKey: string): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const first = group.get(firstKey)?.value;
    const second = group.get(secondKey)?.value;
    return first === second ? null : { fieldsMismatch: true };
  };
}
