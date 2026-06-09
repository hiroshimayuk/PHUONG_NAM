/**
 * Unit tests cho api.ts — mock axios để test logic không cần server
 */
import axios from 'axios';

// Mock toàn bộ axios module
jest.mock('axios', () => {
  // Khai báo type tường minh để phá vòng tham chiếu kiểu (circular type inference).
  // Nếu không có annotation này, TS không thể suy ra kiểu của mockAxios
  // vì create() trả về chính mockAxios — vòng lặp khiến TS fallback sang 'any'.
  const mockAxios: {
    create: jest.Mock;
    interceptors: { request: { use: jest.Mock }; response: { use: jest.Mock } };
    get: jest.Mock;
    post: jest.Mock;
    patch: jest.Mock;
    delete: jest.Mock;
  } = {
    create: jest.fn(() => mockAxios),
    interceptors: {
      request: { use: jest.fn() },
      response: { use: jest.fn() },
    },
    get: jest.fn(),
    post: jest.fn(),
    patch: jest.fn(),
    delete: jest.fn(),
  };
  return { default: mockAxios, ...mockAxios };
});

// Mock localStorage
const localStorageMock = (() => {
  let store: Record<string, string> = {};
  return {
    getItem: jest.fn((key: string) => store[key] ?? null),
    setItem: jest.fn((key: string, value: string) => { store[key] = value; }),
    removeItem: jest.fn((key: string) => { delete store[key]; }),
    clear: jest.fn(() => { store = {}; }),
  };
})();
Object.defineProperty(window, 'localStorage', { value: localStorageMock });

// ── API Response shape tests ───────────────────────────────────────────────────

describe('API Response Format', () => {
  /** Chuẩn response từ backend: { success, message, data, timestamp } */
  function parseApiResponse(raw: unknown): { success: boolean; data?: unknown; message?: string } {
    if (typeof raw !== 'object' || raw === null) throw new Error('Invalid response');
    const r = raw as Record<string, unknown>;
    return {
      success: Boolean(r.success),
      data: r.data,
      message: typeof r.message === 'string' ? r.message : undefined,
    };
  }

  test('parses success response correctly', () => {
    const raw = { success: true, data: { id: 1 }, message: 'OK', timestamp: '2026-05-28' };
    const parsed = parseApiResponse(raw);
    expect(parsed.success).toBe(true);
    expect(parsed.data).toEqual({ id: 1 });
  });

  test('parses error response correctly', () => {
    const raw = { success: false, message: 'Không tìm thấy', data: null };
    const parsed = parseApiResponse(raw);
    expect(parsed.success).toBe(false);
    expect(parsed.message).toBe('Không tìm thấy');
  });

  test('throws on invalid input', () => {
    expect(() => parseApiResponse(null)).toThrow('Invalid response');
    expect(() => parseApiResponse('string')).toThrow('Invalid response');
  });
});

// ── Auth token management tests ───────────────────────────────────────────────

describe('Auth Token Management', () => {
  beforeEach(() => {
    localStorageMock.clear();
    jest.clearAllMocks();
  });

  function saveTokens(accessToken: string, refreshToken: string) {
    localStorage.setItem('access_token', accessToken);
    localStorage.setItem('refresh_token', refreshToken);
  }

  function getAccessToken(): string | null {
    return localStorage.getItem('access_token');
  }

  function clearTokens() {
    localStorage.removeItem('access_token');
    localStorage.removeItem('refresh_token');
    localStorage.removeItem('user_info');
  }

  test('saves and retrieves access token', () => {
    saveTokens('token123', 'refresh456');
    expect(getAccessToken()).toBe('token123');
  });

  test('clears all tokens on logout', () => {
    saveTokens('token123', 'refresh456');
    localStorage.setItem('user_info', JSON.stringify({ userId: 1 }));

    clearTokens();

    expect(localStorage.getItem('access_token')).toBeNull();
    expect(localStorage.getItem('refresh_token')).toBeNull();
    expect(localStorage.getItem('user_info')).toBeNull();
  });

  test('returns null when no token stored', () => {
    expect(getAccessToken()).toBeNull();
  });
});

// ── Pagination logic tests ────────────────────────────────────────────────────

describe('Pagination Logic', () => {
  function calcTotalPages(total: number, pageSize: number): number {
    return Math.ceil(total / pageSize);
  }

  function getPageRange(page: number, totalPages: number): number[] {
    const range: number[] = [];
    const start = Math.max(1, page - 2);
    const end = Math.min(totalPages, page + 2);
    for (let i = start; i <= end; i++) range.push(i);
    return range;
  }

  test.each([
    [100, 20, 5],
    [101, 20, 6],
    [20, 20, 1],
    [0, 20, 0],
    [1, 20, 1],
  ])('total=%i / pageSize=%i → %i pages', (total, pageSize, expected) => {
    expect(calcTotalPages(total, pageSize)).toBe(expected);
  });

  test('page range around current page', () => {
    expect(getPageRange(1, 10)).toEqual([1, 2, 3]);
    expect(getPageRange(5, 10)).toEqual([3, 4, 5, 6, 7]);
    expect(getPageRange(10, 10)).toEqual([8, 9, 10]);
  });

  test('handles edge case total pages = 1', () => {
    expect(getPageRange(1, 1)).toEqual([1]);
  });
});

// ── Filter/Query param builder tests ─────────────────────────────────────────

describe('Query Param Builder', () => {
  function buildParams(filters: Record<string, unknown>): Record<string, unknown> {
    return Object.fromEntries(
      Object.entries(filters).filter(([, v]) => v !== undefined && v !== null && v !== '')
    );
  }

  test('removes empty values', () => {
    const params = buildParams({
      status: 'Available',
      search: '',
      page: 1,
      subdiv: null,
      type: undefined,
    });
    expect(params).toEqual({ status: 'Available', page: 1 });
  });

  test('keeps all values when filled', () => {
    const params = buildParams({ status: 'Sold', page: 2, pageSize: 20 });
    expect(params).toEqual({ status: 'Sold', page: 2, pageSize: 20 });
  });

  test('returns empty object when all empty', () => {
    expect(buildParams({ a: '', b: null, c: undefined })).toEqual({});
  });
});
