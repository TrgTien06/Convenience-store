import { useState, useEffect } from 'react';
import { HiOutlineUser, HiOutlineMail, HiOutlinePhone, HiOutlineLockClosed, HiOutlineLocationMarker } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import useAuthStore from '../../stores/authStore';
import toast from 'react-hot-toast';

export default function ProfilePage() {
  const { user, isAuthenticated, login } = useAuthStore();
  const [activeTab, setActiveTab] = useState<'info' | 'password' | 'address'>('info');

  // Profile form
  const [fullName, setFullName] = useState(user?.fullName || '');
  const [phone, setPhone] = useState(user?.phone || '');
  const [email, setEmail] = useState(user?.email || '');
  const [savingProfile, setSavingProfile] = useState(false);

  // Address form
  const [address, setAddress] = useState(user?.address || '');
  const [savingAddress, setSavingAddress] = useState(false);

  // Password form
  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [savingPassword, setSavingPassword] = useState(false);

  useEffect(() => {
    if (user) {
      setFullName(user.fullName || '');
      setPhone(user.phone || '');
      setEmail(user.email || '');
      setAddress(user.address || '');
    }
  }, [user]);

  const handleUpdateProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!fullName.trim()) {
      toast.error('Vui lòng nhập họ tên!');
      return;
    }

    setSavingProfile(true);
    try {
      const res = await axiosClient.put(`/Users/${user?.userId}`, {
        fullName: fullName.trim(),
        phone: phone.trim(),
        address: address.trim() // Keep current address
      });

      const updatedUser = { ...user!, fullName: fullName.trim(), phone: phone.trim(), address: address.trim() };
      localStorage.setItem('user', JSON.stringify(updatedUser));
      login(localStorage.getItem('token')!, updatedUser);

      toast.success('Cập nhật thông tin thành công!');
    } catch (err: any) {
      const msg = err.response?.data?.message || 'Cập nhật thất bại!';
      toast.error(msg);
    } finally {
      setSavingProfile(false);
    }
  };

  const handleUpdateAddress = async (e: React.FormEvent) => {
    e.preventDefault();
    setSavingAddress(true);
    try {
      const res = await axiosClient.put(`/Users/${user?.userId}`, {
        fullName: fullName.trim(),
        phone: phone.trim(),
        address: address.trim()
      });

      const updatedUser = { ...user!, fullName: fullName.trim(), phone: phone.trim(), address: address.trim() };
      localStorage.setItem('user', JSON.stringify(updatedUser));
      login(localStorage.getItem('token')!, updatedUser);

      toast.success('Đã lưu địa chỉ giao hàng mặc định!');
    } catch (err: any) {
      const msg = err.response?.data?.message || 'Lưu địa chỉ thất bại!';
      toast.error(msg);
    } finally {
      setSavingAddress(false);
    }
  };

  const handleChangePassword = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!currentPassword || !newPassword || !confirmPassword) {
      toast.error('Vui lòng điền đầy đủ thông tin!');
      return;
    }
    if (newPassword.length < 6) {
      toast.error('Mật khẩu mới phải có ít nhất 6 ký tự!');
      return;
    }
    if (newPassword !== confirmPassword) {
      toast.error('Mật khẩu xác nhận không khớp!');
      return;
    }

    setSavingPassword(true);
    try {
      await axiosClient.post('/Auth/change-password', {
        userId: user?.userId,
        currentPassword,
        newPassword,
      });

      toast.success('Đổi mật khẩu thành công!');
      setCurrentPassword('');
      setNewPassword('');
      setConfirmPassword('');
    } catch (err: any) {
      const msg = err.response?.data?.message || 'Đổi mật khẩu thất bại!';
      toast.error(msg);
    } finally {
      setSavingPassword(false);
    }
  };

  if (!isAuthenticated) {
    return (
      <div className="max-w-md mx-auto px-4 py-16 text-center">
        <div className="text-6xl mb-4">🔐</div>
        <p className="text-gray-500">Vui lòng đăng nhập</p>
      </div>
    );
  }

  return (
    <div className="max-w-2xl mx-auto px-4 py-6">
      <h1 className="text-2xl font-bold text-gray-800 mb-6">👤 Tài khoản của tôi</h1>

      {/* Tabs */}
      <div className="flex gap-1 mb-6 bg-gray-100 rounded-lg p-1">
        <button
          onClick={() => setActiveTab('info')}
          className={`flex-1 py-2 px-4 rounded-lg text-sm font-medium transition-colors ${
            activeTab === 'info'
              ? 'bg-white text-blue-700 shadow-sm'
              : 'text-gray-600 hover:text-gray-800'
          }`}
        >
          Thông tin cá nhân
        </button>
        <button
          onClick={() => setActiveTab('address')}
          className={`flex-1 py-2 px-4 rounded-lg text-sm font-medium transition-colors ${
            activeTab === 'address'
              ? 'bg-white text-blue-700 shadow-sm'
              : 'text-gray-600 hover:text-gray-800'
          }`}
        >
          Sổ địa chỉ
        </button>
        <button
          onClick={() => setActiveTab('password')}
          className={`flex-1 py-2 px-4 rounded-lg text-sm font-medium transition-colors ${
            activeTab === 'password'
              ? 'bg-white text-blue-700 shadow-sm'
              : 'text-gray-600 hover:text-gray-800'
          }`}
        >
          Đổi mật khẩu
        </button>
      </div>

      {/* Profile Tab */}
      {activeTab === 'info' && (
        <form onSubmit={handleUpdateProfile} className="bg-white rounded-xl shadow-sm p-6 space-y-5">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              <HiOutlineUser className="inline mr-1" /> Họ tên
            </label>
            <input
              type="text"
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Nhập họ tên"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              <HiOutlineMail className="inline mr-1" /> Email
            </label>
            <input
              type="email"
              value={email}
              disabled
              className="w-full px-3 py-2 border border-gray-200 rounded-lg bg-gray-50 text-gray-500 cursor-not-allowed"
            />
            <p className="text-xs text-gray-400 mt-1">Email không thể thay đổi</p>
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              <HiOutlinePhone className="inline mr-1" /> Số điện thoại
            </label>
            <input
              type="tel"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Nhập số điện thoại"
            />
          </div>

          <button
            type="submit"
            disabled={savingProfile}
            className="w-full bg-blue-600 text-white py-2.5 rounded-lg font-medium hover:bg-blue-700 disabled:opacity-50 transition-colors"
          >
            {savingProfile ? 'Đang lưu...' : 'Lưu thay đổi'}
          </button>
        </form>
      )}

      {/* Address Tab */}
      {activeTab === 'address' && (
        <form onSubmit={handleUpdateAddress} className="bg-white rounded-xl shadow-sm p-6 space-y-5">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              <HiOutlineLocationMarker className="inline mr-1" /> Địa chỉ giao hàng mặc định
            </label>
            <textarea
              value={address}
              onChange={(e) => setAddress(e.target.value)}
              rows={4}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
              placeholder="Nhập địa chỉ nhận hàng thường xuyên của bạn (Số nhà, tên đường, phường/xã, quận/huyện, tỉnh/thành phố)"
            />
            <p className="text-sm text-gray-500 mt-2">Địa chỉ này sẽ được điền tự động khi bạn đặt hàng giao tận nơi trực tuyến.</p>
          </div>

          <button
            type="submit"
            disabled={savingAddress}
            className="w-full bg-blue-600 text-white py-2.5 rounded-lg font-medium hover:bg-blue-700 disabled:opacity-50 transition-colors"
          >
            {savingAddress ? 'Đang lưu...' : 'Lưu địa chỉ'}
          </button>
        </form>
      )}

      {/* Password Tab */}
      {activeTab === 'password' && (
        <form onSubmit={handleChangePassword} className="bg-white rounded-xl shadow-sm p-6 space-y-5">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              <HiOutlineLockClosed className="inline mr-1" /> Mật khẩu hiện tại
            </label>
            <input
              type="password"
              value={currentPassword}
              onChange={(e) => setCurrentPassword(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Nhập mật khẩu hiện tại"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              <HiOutlineLockClosed className="inline mr-1" /> Mật khẩu mới
            </label>
            <input
              type="password"
              value={newPassword}
              onChange={(e) => setNewPassword(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Nhập mật khẩu mới (ít nhất 6 ký tự)"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              <HiOutlineLockClosed className="inline mr-1" /> Xác nhận mật khẩu mới
            </label>
            <input
              type="password"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Nhập lại mật khẩu mới"
            />
          </div>

          <button
            type="submit"
            disabled={savingPassword}
            className="w-full bg-blue-600 text-white py-2.5 rounded-lg font-medium hover:bg-blue-700 disabled:opacity-50 transition-colors"
          >
            {savingPassword ? 'Đang đợi...' : 'Đổi mật khẩu'}
          </button>
        </form>
      )}
    </div>
  );
}

