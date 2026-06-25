import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';

export default function RegisterPage() {
  const [fullName, setFullName] = useState('');
  const [phone, setPhone] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!fullName.trim() || !phone.trim() || !email.trim() || !password) {
      toast.error('Vui lòng điền đầy đủ thông tin!');
      return;
    }

    if (password.length < 6) {
      toast.error('Mật khẩu phải có ít nhất 6 ký tự!');
      return;
    }

    if (password !== confirmPassword) {
      toast.error('Mật khẩu xác nhận không khớp!');
      return;
    }

    setLoading(true);
    try {
      const res = await axiosClient.post('/Auth/register', {
        fullName: fullName.trim(),
        phone: phone.trim(),
        email: email.trim(),
        password: password,
        confirmPassword: confirmPassword,
      });

      const data = res.data;
      if (data.success) {
        toast.success('Đăng ký thành công! Vui lòng đăng nhập.');
        navigate('/customer-login');
      } else {
        toast.error(data.message || 'Đăng ký thất bại!');
      }
    } catch (err: any) {
      const errData = err.response?.data;
      let msg = 'Đăng ký thất bại!';
      if (errData?.message) {
        msg = errData.message;
      } else if (errData?.errors) {
        const allErrors = Object.values(errData.errors).flat();
        msg = allErrors.join(', ');
      } else if (typeof errData === 'string') {
        msg = errData;
      }
      toast.error(msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-600 via-indigo-700 to-purple-800 flex items-center justify-center p-4 relative overflow-hidden">
      {/* Decorative elements */}
      <div className="absolute top-0 right-0 w-72 h-72 bg-white/5 rounded-full translate-x-1/3 -translate-y-1/3" />
      <div className="absolute bottom-0 left-0 w-96 h-96 bg-white/5 rounded-full -translate-x-1/3 translate-y-1/3" />
      <div className="absolute top-1/3 left-1/4 w-40 h-40 bg-yellow-400/5 rounded-full" />

      <div className="bg-white/95 backdrop-blur-xl rounded-3xl shadow-2xl w-full max-w-md p-8 relative z-10 animate-scale-in">
        <div className="text-center mb-6">
          <div className="text-6xl mb-4 animate-float">🏪</div>
          <h1 className="text-3xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent">
            Tạo tài khoản
          </h1>
          <p className="text-gray-500 mt-2">Đăng ký để mua sắm tại HTT</p>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4" autoComplete="off">
          <div className="animate-fade-in-up" style={{ animationDelay: '0.05s', opacity: 0 }}>
            <label className="block text-sm font-semibold text-gray-700 mb-1.5">Họ tên *</label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-gray-400">👤</span>
              <input
                type="text"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                placeholder="Nguyen Van A"
                className="w-full pl-12 pr-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent bg-gray-50/50 transition-all duration-200 hover:border-blue-300"
                autoComplete="off"
                required
              />
            </div>
          </div>

          <div className="animate-fade-in-up" style={{ animationDelay: '0.1s', opacity: 0 }}>
            <label className="block text-sm font-semibold text-gray-700 mb-1.5">Số điện thoại *</label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-gray-400">📱</span>
              <input
                type="tel"
                value={phone}
                onChange={(e) => setPhone(e.target.value)}
                placeholder="0901234567"
                className="w-full pl-12 pr-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent bg-gray-50/50 transition-all duration-200 hover:border-blue-300"
                autoComplete="off"
                required
              />
            </div>
          </div>

          <div className="animate-fade-in-up" style={{ animationDelay: '0.15s', opacity: 0 }}>
            <label className="block text-sm font-semibold text-gray-700 mb-1.5">Email *</label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-gray-400">✉️</span>
              <input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="email@example.com"
                className="w-full pl-12 pr-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent bg-gray-50/50 transition-all duration-200 hover:border-blue-300"
                autoComplete="off"
                required
              />
            </div>
          </div>

          <div className="animate-fade-in-up" style={{ animationDelay: '0.2s', opacity: 0 }}>
            <label className="block text-sm font-semibold text-gray-700 mb-1.5">Mật khẩu *</label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-gray-400">🔒</span>
              <input
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                placeholder="Ít nhất 6 ký tự"
                className="w-full pl-12 pr-4 py-3 border border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent bg-gray-50/50 transition-all duration-200 hover:border-blue-300"
                autoComplete="new-password"
                required
              />
            </div>
          </div>

          <div className="animate-fade-in-up" style={{ animationDelay: '0.25s', opacity: 0 }}>
            <label className="block text-sm font-semibold text-gray-700 mb-1.5">Xác nhận mật khẩu *</label>
            <div className="relative">
              <span className="absolute left-4 top-1/2 -translate-y-1/2 text-gray-400">🔐</span>
              <input
                type="password"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                placeholder="Nhập lại mật khẩu"
                className={`w-full pl-12 pr-4 py-3 border rounded-xl focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent bg-gray-50/50 transition-all duration-200 hover:border-blue-300 ${
                  confirmPassword && confirmPassword !== password
                    ? 'border-red-400 bg-red-50/50'
                    : 'border-gray-200'
                }`}
                autoComplete="new-password"
                required
              />
            </div>
            {confirmPassword && confirmPassword !== password && (
              <p className="text-xs text-red-500 mt-1.5 flex items-center gap-1">⚠️ Mật khẩu không khớp</p>
            )}
          </div>

          <div className="animate-fade-in-up" style={{ animationDelay: '0.3s', opacity: 0 }}>
            <button
              type="submit"
              disabled={loading}
              className="w-full bg-gradient-to-r from-blue-600 to-purple-600 text-white py-3.5 rounded-xl font-semibold hover:from-blue-700 hover:to-purple-700 disabled:opacity-50 transition-all duration-300 shadow-lg shadow-blue-500/30 hover:shadow-xl hover:shadow-blue-500/40 hover:-translate-y-0.5 active:translate-y-0"
            >
              {loading ? (
                <span className="flex items-center justify-center gap-2">
                  <svg className="animate-spin h-5 w-5" viewBox="0 0 24 24">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" fill="none" />
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                  </svg>
                  Đang xử lý...
                </span>
              ) : (
                'Đăng ký tài khoản'
              )}
            </button>
          </div>
        </form>

        <div className="mt-6 flex items-center gap-3">
          <div className="flex-1 h-px bg-gray-200" />
          <span className="text-xs text-gray-400 font-medium">HOẶC</span>
          <div className="flex-1 h-px bg-gray-200" />
        </div>

        <div className="mt-4 text-center text-sm text-gray-600">
          Đã có tài khoản?{' '}
          <Link to="/customer-login" className="text-blue-600 font-semibold hover:text-blue-700 transition-colors">
            Đăng nhập
          </Link>
        </div>
      </div>
    </div>
  );
}
