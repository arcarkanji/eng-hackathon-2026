/**
 * Runtime configuration for the chat-widget library. The API base must be set by
 * the consumer — an Angular host calls setApiBaseUrl() during bootstrap, and the
 * embeddable <askhr-chat> widget sets it from the `api-base` attribute. Defaults to
 * the local dev API so the in-repo demo works out of the box.
 */
export const runtimeConfig = {
  apiBaseUrl: 'http://localhost:5056/api'
};

export function setApiBaseUrl(url: string | null | undefined): void {
  const trimmed = (url ?? '').trim();
  if (!trimmed) {
    return;
  }
  runtimeConfig.apiBaseUrl = trimmed.replace(/\/+$/, '');
}
