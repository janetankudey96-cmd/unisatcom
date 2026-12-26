import { fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import App from './App';

describe('foundation portal shell', () => {
  it('shows an inactive dashboard and keeps business actions disabled', () => {
    render(<App />);
    expect(screen.getByRole('heading', { name: 'Dashboard' })).toBeInTheDocument();
    expect(screen.getByText(/Registration, partner records, repairs, reports, authentication, payments and integrations are not enabled/)).toBeInTheDocument();
    expect(screen.getByText('Business workflows are disabled in this technical foundation.')).toBeInTheDocument();
  });

  it('changes only the placeholder section when navigation is selected', () => {
    const { container } = render(<App />);
    fireEvent.click(container.querySelector('.sidebar .nav-list button:nth-of-type(2)')!);
    expect(screen.getByRole('heading', { level: 1, name: 'Partner management' })).toBeInTheDocument();
    expect(container.querySelector('.notice-card h2')?.textContent).toBe('Inactive placeholder');
  });
});
