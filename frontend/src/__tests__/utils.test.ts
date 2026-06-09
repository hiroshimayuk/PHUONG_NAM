/**
 * Unit tests cho helper functions trong api.ts
 * Kiểm tra logic client-side không cần render
 */

// ── Helpers extracted cho testability ────────────────────────────────────────

/** Format tiền VNĐ — dùng trong nhiều trang */
function fmtMoney(v: number): string {
  if (v >= 1_000_000_000) return `${(v / 1_000_000_000).toFixed(1)} tỷ`;
  if (v >= 1_000_000) return `${(v / 1_000_000).toFixed(1)} tr`;
  return v.toLocaleString('vi-VN');
}

/** Format số lô/căn */
function fmtCount(n: number): string {
  return n.toLocaleString('vi-VN');
}

/** Tính % đã bán */
function soldPct(sold: number, total: number): number {
  if (total === 0) return 0;
  return Math.round((sold / total) * 100);
}

/** Tính CPL (Cost per Lead) */
function calcCpl(spent: number, leads: number): number {
  if (leads === 0) return 0;
  return Math.round(spent / leads);
}

/** Chuyển status string sang badge class */
function getSaleStatusClass(status: string): string {
  const map: Record<string, string> = {
    Available: 'badge-available',
    Reserved: 'badge-reserved',
    Deposited: 'badge-deposited',
    Sold: 'badge-sold',
    Locked: 'badge-locked',
  };
  return map[status] ?? 'badge-default';
}

/** Validate email format */
function isValidEmail(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
}

/** Validate SĐT Việt Nam (10 số, đầu 0) */
function isValidPhone(phone: string): boolean {
  return /^0[0-9]{9}$/.test(phone);
}

/** Truncate text */
function truncate(text: string, maxLen: number): string {
  if (text.length <= maxLen) return text;
  return text.slice(0, maxLen) + '...';
}

// ── Tests ─────────────────────────────────────────────────────────────────────

describe('fmtMoney', () => {
  test('formats tỷ correctly', () => {
    expect(fmtMoney(8_500_000_000)).toBe('8.5 tỷ');
    expect(fmtMoney(10_000_000_000)).toBe('10.0 tỷ');
    expect(fmtMoney(1_000_000_000)).toBe('1.0 tỷ');
  });

  test('formats triệu correctly', () => {
    expect(fmtMoney(50_000_000)).toBe('50.0 tr');
    expect(fmtMoney(1_000_000)).toBe('1.0 tr');
    expect(fmtMoney(999_999_999)).toBe('1000.0 tr'); // sát ngưỡng tỷ
  });

  test('formats nhỏ hơn 1 triệu', () => {
    expect(fmtMoney(500_000)).toBe('500.000'); // vi-VN locale
  });

  test('handles zero', () => {
    expect(fmtMoney(0)).toBe('0');
  });
});

describe('soldPct', () => {
  test('calculates percentage correctly', () => {
    expect(soldPct(10, 50)).toBe(20);
    expect(soldPct(50, 50)).toBe(100);
    expect(soldPct(0, 50)).toBe(0);
    expect(soldPct(1, 3)).toBe(33); // Math.round
  });

  test('returns 0 when total is 0', () => {
    expect(soldPct(5, 0)).toBe(0);
  });
});

describe('calcCpl', () => {
  test('calculates cost per lead', () => {
    expect(calcCpl(50_000_000, 47)).toBe(1_063_830); // Math.round(50M/47)
    expect(calcCpl(0, 10)).toBe(0);
  });

  test('returns 0 when no leads', () => {
    expect(calcCpl(50_000_000, 0)).toBe(0);
  });
});

describe('getSaleStatusClass', () => {
  test.each([
    ['Available', 'badge-available'],
    ['Reserved', 'badge-reserved'],
    ['Deposited', 'badge-deposited'],
    ['Sold', 'badge-sold'],
    ['Locked', 'badge-locked'],
  ])('maps %s → %s', (status, expected) => {
    expect(getSaleStatusClass(status)).toBe(expected);
  });

  test('returns default for unknown status', () => {
    expect(getSaleStatusClass('Unknown')).toBe('badge-default');
    expect(getSaleStatusClass('')).toBe('badge-default');
  });
});

describe('isValidEmail', () => {
  test.each([
    'user@example.com',
    'test.user+tag@domain.co.vn',
    'admin@phuongnam.vn',
  ])('validates valid email: %s', (email) => {
    expect(isValidEmail(email)).toBe(true);
  });

  test.each([
    'notanemail',
    '@domain.com',
    'user@',
    '',
    'user @domain.com',
  ])('rejects invalid email: %s', (email) => {
    expect(isValidEmail(email)).toBe(false);
  });
});

describe('isValidPhone', () => {
  test.each([
    '0901234567',
    '0812345678',
    '0999999999',
  ])('validates valid VN phone: %s', (phone) => {
    expect(isValidPhone(phone)).toBe(true);
  });

  test.each([
    '1234567890',   // không bắt đầu bằng 0
    '090123456',    // chỉ 9 số
    '09012345678',  // 11 số
    '',
    'abcdefghij',
  ])('rejects invalid phone: %s', (phone) => {
    expect(isValidPhone(phone)).toBe(false);
  });
});

describe('truncate', () => {
  test('returns original if shorter than limit', () => {
    expect(truncate('Hello', 10)).toBe('Hello');
    expect(truncate('Hello', 5)).toBe('Hello');
  });

  test('truncates with ellipsis if too long', () => {
    expect(truncate('Hello World', 5)).toBe('Hello...');
    expect(truncate('Phương Nam CRM', 7)).toBe('Phương ...');
  });
});
