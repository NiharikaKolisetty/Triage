import { HttpErrorResponse } from '@angular/common/http';

const DEFAULT_MESSAGE = 'Something went wrong. Please try again.';

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

/** Turns any API error into a message that is safe to show to the user. */
export function getErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return DEFAULT_MESSAGE;
  }

  if (error.status === 0) {
    return 'Cannot reach the server. Check your connection and try again.';
  }

  if (error.status === 429) {
    return 'Too many attempts. Please wait a minute and try again.';
  }

  const body: unknown = error.error;
  if (isRecord(body)) {
    // Our own errors: { message: "..." }
    const message = body['message'];
    if (typeof message === 'string' && message.length > 0) {
      return message;
    }

    // ASP.NET model-validation errors: { errors: { Field: ["..."] } }
    const errors = body['errors'];
    if (isRecord(errors)) {
      for (const value of Object.values(errors)) {
        if (Array.isArray(value) && typeof value[0] === 'string') {
          return value[0];
        }
      }
    }
  }

  return DEFAULT_MESSAGE;
}
