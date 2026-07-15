const BASE_URL = 'http://localhost:5000/api/v1/weather';

/**
 * Central fetch wrapper. Every call to the backend goes through here so
 * error handling and response parsing stay in one place, instead of being
 * duplicated across components.
 */
async function request(path) {
  let response;
  try {
    response = await fetch(`${BASE_URL}${path}`);
  } catch (networkErr) {
    throw { code: 'NETWORK_ERROR', message: 'Could not reach the server. Is the backend running?' };
  }

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    // Backend always returns { code, message } on error (see ExceptionHandlingMiddleware)
    throw data ?? { code: 'UNKNOWN_ERROR', message: 'Something went wrong.' };
  }

  return data;
}

export function getCurrentWeather(query) {
  return request(`/current?q=${encodeURIComponent(query)}`);
}

export function getForecast(query, days = 3) {
  return request(`/forecast?q=${encodeURIComponent(query)}&days=${days}`);
}

export function searchLocations(query) {
  return request(`/search?q=${encodeURIComponent(query)}`);
}
