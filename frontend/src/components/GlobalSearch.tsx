'use client';
import { useState, useEffect, useRef } from 'react';
import Link from 'next/link';
import { searchApi } from '@/lib/api';

export default function GlobalSearch() {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<any>(null);
  const [loading, setLoading] = useState(false);
  const [isOpen, setIsOpen] = useState(false);
  const wrapperRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (wrapperRef.current && !wrapperRef.current.contains(event.target as Node)) {
        setIsOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  useEffect(() => {
    if (!query.trim()) {
      setResults(null);
      setIsOpen(false);
      return;
    }

    const delayDebounceFn = setTimeout(async () => {
      try {
        setLoading(true);
        const res = await searchApi.globalSearch(query);
        setResults(res.data.data);
        setIsOpen(true);
      } catch (error) {
        console.error('Search error:', error);
      } finally {
        setLoading(false);
      }
    }, 400);

    return () => clearTimeout(delayDebounceFn);
  }, [query]);

  const hasResults = results && (results.properties.length > 0 || results.customers.length > 0 || results.transactions.length > 0);

  return (
    <div ref={wrapperRef} style={{ position: 'relative', margin: '0 16px 12px', zIndex: 100 }}>
      <div style={{ position: 'relative' }}>
        <input
          type="text"
          placeholder="Tìm kiếm..."
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          onFocus={() => { if (query.trim()) setIsOpen(true); }}
          style={{
            width: '100%',
            padding: '8px 12px 8px 32px',
            borderRadius: '6px',
            border: '1px solid var(--border)',
            background: 'var(--surface)',
            color: 'var(--text-primary)',
            fontSize: '13px'
          }}
        />
        <svg style={{ position: 'absolute', left: 10, top: 10, color: 'var(--text-muted)' }} width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
          <circle cx="11" cy="11" r="8"></circle>
          <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
        </svg>
        {loading && (
          <div className="loading-ring" style={{ position: 'absolute', right: 10, top: 10, width: 14, height: 14, borderWidth: 2 }} />
        )}
      </div>

      {isOpen && (
        <div style={{
          position: 'absolute',
          top: '100%',
          left: 0,
          right: 0,
          marginTop: 4,
          background: 'var(--bg-card)',
          border: '1px solid var(--border)',
          borderRadius: 8,
          boxShadow: '0 4px 12px rgba(0,0,0,0.15)',
          maxHeight: '60vh',
          overflowY: 'auto',
          fontSize: 13
        }}>
          {!hasResults && !loading && (
            <div style={{ padding: 12, textAlign: 'center', color: 'var(--text-muted)' }}>
              Không tìm thấy kết quả phù hợp.
            </div>
          )}

          {results?.properties?.length > 0 && (
            <div>
              <div style={{ padding: '6px 12px', fontSize: 11, fontWeight: 600, color: 'var(--text-muted)', background: 'var(--surface)' }}>BẤT ĐỘNG SẢN</div>
              {results.properties.map((p: any) => (
                <Link key={p.id} href={p.link} onClick={() => setIsOpen(false)} style={{ display: 'block', padding: '8px 12px', borderBottom: '1px solid var(--border)', textDecoration: 'none' }}>
                  <div style={{ color: 'var(--text-primary)', fontWeight: 600 }}>{p.title}</div>
                  <div style={{ color: 'var(--text-secondary)', fontSize: 11 }}>{p.subtitle}</div>
                </Link>
              ))}
            </div>
          )}

          {results?.customers?.length > 0 && (
            <div>
              <div style={{ padding: '6px 12px', fontSize: 11, fontWeight: 600, color: 'var(--text-muted)', background: 'var(--surface)' }}>KHÁCH HÀNG</div>
              {results.customers.map((c: any) => (
                <Link key={c.id} href={c.link} onClick={() => setIsOpen(false)} style={{ display: 'block', padding: '8px 12px', borderBottom: '1px solid var(--border)', textDecoration: 'none' }}>
                  <div style={{ color: 'var(--text-primary)', fontWeight: 600 }}>{c.title}</div>
                  <div style={{ color: 'var(--text-secondary)', fontSize: 11 }}>{c.subtitle}</div>
                </Link>
              ))}
            </div>
          )}

          {results?.transactions?.length > 0 && (
            <div>
              <div style={{ padding: '6px 12px', fontSize: 11, fontWeight: 600, color: 'var(--text-muted)', background: 'var(--surface)' }}>GIAO DỊCH</div>
              {results.transactions.map((t: any) => (
                <Link key={t.id} href={t.link} onClick={() => setIsOpen(false)} style={{ display: 'block', padding: '8px 12px', borderBottom: '1px solid var(--border)', textDecoration: 'none' }}>
                  <div style={{ color: 'var(--text-primary)', fontWeight: 600 }}>{t.title}</div>
                  <div style={{ color: 'var(--text-secondary)', fontSize: 11 }}>{t.subtitle}</div>
                </Link>
              ))}
            </div>
          )}
        </div>
      )}
    </div>
  );
}
