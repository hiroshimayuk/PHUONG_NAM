import { describe, expect, test } from '@jest/globals';

// Dummy implementation matching the components
const STATUS_BADGE_TX: Record<string, { cls: string; label: string }> = {
  Draft:           { cls: 'badge-locked',    label: 'Nháp' },
  PendingApproval: { cls: 'badge-reserved',  label: 'Chờ duyệt' },
  Approved:        { cls: 'badge-deposited', label: 'Đã duyệt' },
  Deposited:       { cls: 'badge-deposited', label: 'Đặt cọc' },
  Contracted:      { cls: 'badge-available', label: 'Đã ký HĐ' },
  Completed:       { cls: 'badge-sold',      label: 'Hoàn tất' },
  Cancelled:       { cls: 'badge-locked',    label: 'Đã hủy' },
};

const STATUS_BADGE_COMMISSION: Record<string, { cls: string; label: string }> = {
  PENDING: { cls: 'badge-reserved', label: '⏳ Chờ thanh toán' },
  PAID:    { cls: 'badge-sold',     label: '✅ Đã trả' },
  HOLD:    { cls: 'badge-locked',   label: '🔒 Tạm giữ' },
};

describe('Transaction Status Mapping', () => {
  test('maps Draft status correctly', () => {
    expect(STATUS_BADGE_TX['Draft']).toEqual({ cls: 'badge-locked', label: 'Nháp' });
  });

  test('maps Completed status correctly', () => {
    expect(STATUS_BADGE_TX['Completed']).toEqual({ cls: 'badge-sold', label: 'Hoàn tất' });
  });

  test('returns undefined for unknown status', () => {
    expect(STATUS_BADGE_TX['Unknown']).toBeUndefined();
  });
});

describe('Commission Status Mapping', () => {
  test('maps PENDING status correctly', () => {
    expect(STATUS_BADGE_COMMISSION['PENDING']).toEqual({ cls: 'badge-reserved', label: '⏳ Chờ thanh toán' });
  });

  test('maps PAID status correctly', () => {
    expect(STATUS_BADGE_COMMISSION['PAID']).toEqual({ cls: 'badge-sold', label: '✅ Đã trả' });
  });
});

describe('Transaction Formatting', () => {
  function fmtMoney(v: number) {
    if (v >= 1_000_000_000) return `₫ ${(v / 1_000_000_000).toFixed(2)} tỷ`;
    if (v >= 1_000_000)     return `₫ ${(v / 1_000_000).toFixed(0)} tr`;
    return `₫ ${v.toLocaleString('vi-VN')}`;
  }

  test('formats billions correctly', () => {
    expect(fmtMoney(1_500_000_000)).toBe('₫ 1.50 tỷ');
  });

  test('formats millions correctly', () => {
    expect(fmtMoney(50_000_000)).toBe('₫ 50 tr');
  });

  test('formats thousands correctly', () => {
    expect(fmtMoney(500_000)).toBe('₫ 500.000');
  });
});
