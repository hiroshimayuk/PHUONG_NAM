'use client';
import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';

export default function LoginPage() {
  const { login, isAuthenticated, isLoading } = useAuth();
  const router = useRouter();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [showPassword, setShowPassword] = useState(false);

  // Already logged in → redirect
  useEffect(() => {
    if (!isLoading && isAuthenticated) router.replace('/dashboard');
  }, [isAuthenticated, isLoading, router]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    const result = await login({ email, password });
    if (result.success) {
      router.replace('/dashboard');
    } else {
      setError(result.message ?? 'Đăng nhập thất bại');
      setSubmitting(false);
    }
  };

  if (isLoading) return null;

  return (
    <div className="login-page">
      {/* Background decoration */}
      <div className="login-bg">
        <div className="login-bg-orb login-bg-orb-1" />
        <div className="login-bg-orb login-bg-orb-2" />
        <div className="login-bg-orb login-bg-orb-3" />
      </div>

      {/* Left panel — branding */}
      <div className="login-branding">
        <div className="login-branding-inner">
          <div className="login-logo">
            <div className="login-logo-icon">PN</div>
            <div>
              <div className="login-logo-title">Phương Nam</div>
              <div className="login-logo-sub">CRM System</div>
            </div>
          </div>
          <h1 className="login-headline">
            Hệ thống quản lý<br />
            <span className="login-headline-accent">Bất động sản</span><br />
            chuyên nghiệp
          </h1>
          <p className="login-tagline">
            Quản lý giỏ hàng, khách hàng, giao dịch và dự án<br />
            tập trung trên một nền tảng duy nhất.
          </p>
          <div className="login-stats">
            <div className="login-stat">
              <span className="login-stat-num">5+</span>
              <span className="login-stat-label">Phân khu</span>
            </div>
            <div className="login-stat-divider" />
            <div className="login-stat">
              <span className="login-stat-num">500+</span>
              <span className="login-stat-label">Lô đất</span>
            </div>
            <div className="login-stat-divider" />
            <div className="login-stat">
              <span className="login-stat-num">100%</span>
              <span className="login-stat-label">Bảo mật</span>
            </div>
          </div>
        </div>
      </div>

      {/* Right panel — form */}
      <div className="login-form-panel">
        <div className="login-form-card">
          <div className="login-form-header">
            <h2 className="login-form-title">Đăng nhập</h2>
            <p className="login-form-desc">Nhập thông tin tài khoản để tiếp tục</p>
          </div>

          <form onSubmit={handleSubmit} className="login-form" noValidate>
            {error && (
              <div className="login-error" role="alert">
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                  <circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>
                </svg>
                {error}
              </div>
            )}

            <div className="form-group">
              <label className="form-label" htmlFor="login-email">Email</label>
              <div className="input-wrapper">
                <svg className="input-icon" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                  <path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"/><polyline points="22,6 12,13 2,6"/>
                </svg>
                <input
                  id="login-email"
                  type="email"
                  className="form-input input-with-icon"
                  placeholder="ten@phuongnam.vn"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  autoComplete="email"
                  required
                  disabled={submitting}
                />
              </div>
            </div>

            <div className="form-group">
              <label className="form-label" htmlFor="login-password">Mật khẩu</label>
              <div className="input-wrapper">
                <svg className="input-icon" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                  <rect x="3" y="11" width="18" height="11" rx="2" ry="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/>
                </svg>
                <input
                  id="login-password"
                  type={showPassword ? 'text' : 'password'}
                  className="form-input input-with-icon input-with-icon-right"
                  placeholder="••••••••"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  autoComplete="current-password"
                  required
                  disabled={submitting}
                />
                <button
                  type="button"
                  className="input-icon-right"
                  onClick={() => setShowPassword(!showPassword)}
                  tabIndex={-1}
                  aria-label={showPassword ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'}
                >
                  {showPassword ? (
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                      <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/>
                    </svg>
                  ) : (
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                      <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/>
                    </svg>
                  )}
                </button>
              </div>
            </div>

            <button
              id="btn-login"
              type="submit"
              className="btn btn-primary btn-login"
              disabled={submitting || !email || !password}
            >
              {submitting ? (
                <span className="login-spinner">
                  <span className="spinner-dot" /><span className="spinner-dot" /><span className="spinner-dot" />
                </span>
              ) : (
                <>
                  <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                    <path d="M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4"/><polyline points="10 17 15 12 10 7"/><line x1="15" y1="12" x2="3" y2="12"/>
                  </svg>
                  Đăng nhập
                </>
              )}
            </button>
          </form>

          {/* Demo accounts hint */}
          <div className="login-demo">
            <div className="login-demo-title">Tài khoản demo:</div>
            <div className="login-demo-accounts">
              {[
                { label: 'Giám Đốc', email: 'giamdoc@phuongnam.vn' },
                { label: 'Quản Lý', email: 'quanly@phuongnam.vn' },
                { label: 'Sales', email: 'sales@phuongnam.vn' },
              ].map((acc) => (
                <button
                  key={acc.email}
                  type="button"
                  className="login-demo-btn"
                  onClick={() => { setEmail(acc.email); setPassword('Admin@2025'); }}
                >
                  <span className="login-demo-role">{acc.label}</span>
                  <span className="login-demo-email">{acc.email}</span>
                </button>
              ))}
            </div>
            <div className="login-demo-pass">Password: <code>Admin@2025</code></div>
          </div>
        </div>
      </div>

      <style>{`
        .login-page {
          min-height: 100vh;
          display: flex;
          position: relative;
          overflow: hidden;
          background: var(--bg-primary);
        }
        .login-bg { position: absolute; inset: 0; pointer-events: none; z-index: 0; }
        .login-bg-orb {
          position: absolute;
          border-radius: 50%;
          filter: blur(80px);
          opacity: 0.12;
        }
        .login-bg-orb-1 {
          width: 500px; height: 500px;
          background: hsl(217 91% 60%);
          top: -100px; left: -100px;
        }
        .login-bg-orb-2 {
          width: 400px; height: 400px;
          background: hsl(262 83% 58%);
          bottom: -50px; right: 40%;
        }
        .login-bg-orb-3 {
          width: 300px; height: 300px;
          background: hsl(145 63% 42%);
          top: 40%; right: 10%;
        }

        /* Branding panel */
        .login-branding {
          flex: 1;
          display: flex;
          align-items: center;
          justify-content: center;
          padding: 3rem;
          position: relative;
          z-index: 1;
        }
        .login-branding-inner { max-width: 480px; }
        .login-logo {
          display: flex;
          align-items: center;
          gap: 1rem;
          margin-bottom: 3rem;
        }
        .login-logo-icon {
          width: 52px; height: 52px;
          background: linear-gradient(135deg, hsl(217 91% 60%), hsl(262 83% 58%));
          border-radius: 14px;
          display: flex; align-items: center; justify-content: center;
          font-weight: 800; font-size: 1.1rem; color: white;
          letter-spacing: 0.05em;
          box-shadow: 0 8px 24px hsl(217 91% 60% / 0.35);
        }
        .login-logo-title { font-size: 1.3rem; font-weight: 700; color: var(--text-primary); }
        .login-logo-sub { font-size: 0.8rem; color: var(--text-muted); font-weight: 500; letter-spacing: 0.1em; text-transform: uppercase; }
        .login-headline {
          font-size: clamp(2rem, 3vw, 2.8rem);
          font-weight: 800;
          line-height: 1.2;
          color: var(--text-primary);
          margin: 0 0 1.5rem 0;
        }
        .login-headline-accent {
          background: linear-gradient(135deg, hsl(217 91% 65%), hsl(262 83% 65%));
          -webkit-background-clip: text;
          -webkit-text-fill-color: transparent;
          background-clip: text;
        }
        .login-tagline { color: var(--text-secondary); line-height: 1.7; margin-bottom: 2.5rem; }
        .login-stats { display: flex; align-items: center; gap: 1.5rem; }
        .login-stat { text-align: center; }
        .login-stat-num { display: block; font-size: 1.5rem; font-weight: 800; color: var(--text-primary); }
        .login-stat-label { font-size: 0.75rem; color: var(--text-muted); }
        .login-stat-divider { width: 1px; height: 40px; background: var(--border-color); }

        /* Form panel */
        .login-form-panel {
          width: 480px;
          min-height: 100vh;
          display: flex;
          align-items: center;
          justify-content: center;
          padding: 2rem;
          position: relative;
          z-index: 1;
          background: var(--bg-secondary);
          border-left: 1px solid var(--border-color);
        }
        .login-form-card { width: 100%; max-width: 400px; }
        .login-form-header { margin-bottom: 2rem; }
        .login-form-title { font-size: 1.75rem; font-weight: 700; color: var(--text-primary); margin: 0 0 0.5rem 0; }
        .login-form-desc { color: var(--text-secondary); }
        .login-form { display: flex; flex-direction: column; gap: 1.25rem; }
        .login-error {
          display: flex; align-items: center; gap: 0.5rem;
          padding: 0.75rem 1rem;
          background: hsl(0 84% 60% / 0.1);
          border: 1px solid hsl(0 84% 60% / 0.3);
          border-radius: 8px;
          color: hsl(0 84% 60%);
          font-size: 0.875rem;
        }
        .input-wrapper { position: relative; }
        .input-icon {
          position: absolute;
          left: 0.875rem;
          top: 50%;
          transform: translateY(-50%);
          color: var(--text-muted);
          pointer-events: none;
        }
        .input-with-icon { padding-left: 2.5rem !important; }
        .input-with-icon-right { padding-right: 2.5rem !important; }
        .input-icon-right {
          position: absolute;
          right: 0.875rem;
          top: 50%;
          transform: translateY(-50%);
          background: none; border: none; cursor: pointer;
          color: var(--text-muted);
          display: flex; align-items: center;
          padding: 0;
          transition: color 0.15s;
        }
        .input-icon-right:hover { color: var(--text-primary); }
        .btn-login {
          width: 100%;
          display: flex;
          align-items: center;
          justify-content: center;
          gap: 0.5rem;
          height: 48px;
          font-size: 1rem;
          margin-top: 0.5rem;
        }
        .btn-login:disabled { opacity: 0.6; cursor: not-allowed; }
        .login-spinner { display: flex; gap: 4px; align-items: center; }
        .spinner-dot {
          width: 6px; height: 6px;
          background: white;
          border-radius: 50%;
          animation: spinner-bounce 1.2s infinite ease-in-out;
        }
        .spinner-dot:nth-child(2) { animation-delay: 0.2s; }
        .spinner-dot:nth-child(3) { animation-delay: 0.4s; }
        @keyframes spinner-bounce {
          0%, 80%, 100% { transform: scale(0.6); opacity: 0.4; }
          40% { transform: scale(1); opacity: 1; }
        }

        /* Demo accounts */
        .login-demo {
          margin-top: 2rem;
          padding-top: 1.5rem;
          border-top: 1px solid var(--border-color);
        }
        .login-demo-title { font-size: 0.75rem; font-weight: 600; color: var(--text-muted); text-transform: uppercase; letter-spacing: 0.08em; margin-bottom: 0.75rem; }
        .login-demo-accounts { display: flex; flex-direction: column; gap: 0.5rem; margin-bottom: 0.75rem; }
        .login-demo-btn {
          display: flex; align-items: center; justify-content: space-between;
          padding: 0.6rem 0.875rem;
          background: var(--bg-tertiary);
          border: 1px solid var(--border-color);
          border-radius: 8px;
          cursor: pointer;
          transition: all 0.15s;
          text-align: left;
        }
        .login-demo-btn:hover { border-color: var(--accent-blue); background: hsl(217 91% 60% / 0.08); }
        .login-demo-role { font-size: 0.8rem; font-weight: 600; color: var(--text-primary); }
        .login-demo-email { font-size: 0.75rem; color: var(--text-muted); }
        .login-demo-pass { font-size: 0.8rem; color: var(--text-muted); }
        .login-demo-pass code {
          background: var(--bg-tertiary);
          padding: 0.1rem 0.4rem;
          border-radius: 4px;
          font-family: monospace;
          color: var(--text-primary);
        }

        @media (max-width: 768px) {
          .login-branding { display: none; }
          .login-form-panel { width: 100%; border-left: none; }
        }
      `}</style>
    </div>
  );
}
