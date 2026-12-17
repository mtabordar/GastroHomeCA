export function extractApiErrorMessage(data, fallback) {
  if (data) {
    if (data.errors && typeof data.errors === 'object') {
      const messages = Object.values(data.errors)
        .flat()
        .filter(Boolean);
      if (messages.length > 0) return messages.join(' ');
    }
    if (data.detail) return data.detail;
    if (data.title) return data.title;
    if (data.message) return data.message;
  }
  return fallback;
}

export async function readProblemDetails(response) {
  try {
    return await response.json();
  } catch {
    return {};
  }
}