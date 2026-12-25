// @vitest-environment happy-dom
import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, expect, it, vi } from 'vitest';
import App from './App';

// The routing checks need no database or API credentials.
vi.mock('./utils/indexedDB/initIDB', () => ({ default: () => {} }));
// Iconify would otherwise fetch registration icons during the test.
vi.mock('@iconify/react', () => ({ Icon: () => null }));

afterEach(() => {
  cleanup();
  localStorage.clear();
  vi.restoreAllMocks();
});

it('redirects the root to login and supports a round trip through registration', async () => {
  const user = userEvent.setup();
  window.history.replaceState(null, '', '/');
  render(<App />);

  await screen.findByRole('button', { name: 'Login' });
  expect(window.location.pathname).toBe('/login');
  await user.click(screen.getByText("Don't have an account?"));
  await screen.findByRole('button', { name: 'Register' });
  expect(window.location.pathname).toBe('/register');
  await user.click(screen.getByRole('link', { name: 'Already have an account?' }));
  await screen.findByRole('button', { name: 'Login' });
  expect(window.location.pathname).toBe('/login');
});

it('allows navigation back to login from the unauthorized page', async () => {
  const user = userEvent.setup();
  window.history.replaceState(null, '', '/unauthorized');
  render(<App />);
  await user.click(await screen.findByRole('button', { name: 'Go back to login page' }));
  await waitFor(() => expect(window.location.pathname).toBe('/login'));
  await screen.findByPlaceholderText('Username');
});
