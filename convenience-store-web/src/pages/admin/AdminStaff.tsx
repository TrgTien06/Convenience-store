import { useState, useEffect } from 'react';
import { HiOutlineRefresh, HiOutlinePlus, HiOutlineLockClosed, HiOutlineLockOpen } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import toast from 'react-hot-toast';

interface Staff {
  staffId: number;
  storeId: number | null;
  storeName: string | null;
  fullName: string;
  phone: string;
  role: string;
  username: string;
  isActive: string;
}

export default function AdminStaff() {
  const [staff, setStaff] = useState<Staff[]>([]);
  const [loading, setLoading] = useState(true);
  
  // Modal State
  const [showModal, setShowModal] = useState(false);
  const [form, setForm] = useState({ fullName: '', phone: '', role: 'STAFF', username: '', password: '', storeId: '' });
  const [submitting, setSubmitting] = useState(false);
  const [stores, setStores] = useState<{ storeId: number, name: string }[]>([]);

  const fetchStaff = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/Staff');
      setStaff(res.data?.data || []);
    } catch { toast.error('Không thể tải danh sách nhân viên'); }
    finally { setLoading(false); }
  };

  const fetchStores = async () => {
    try {
      const res = await axiosClient.get('/Stores');
      setStores(res.data?.data || []);
    } catch { /* ignore */ }
  };

  useEffect(() => { 
    fetchStaff(); 
    fetchStores();
  }, []);

  const handleOpenAdd = () => {
    setForm({ fullName: '', phone: '', role: 'STAFF', username: '', password: '', storeId: '' });
    setShowModal(true);
  };

  const handleToggleStatus = async (id: number, currentStatus: string) => {
    if (!window.confirm(`Bạn có chắc chắn muốn ${currentStatus === 'Y' ? 'khóa' : 'mở khóa'} nhân viên này?`)) return;
    try {
      await axiosClient.patch(`/Staff/${id}/toggle-status`);
      toast.success('Đã cập nhật trạng thái');
      fetchStaff();
    } catch { toast.error('Có lỗi xảy ra'); }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.fullName.trim() || !form.username.trim() || !form.password) { toast.error('Vui lòng nhập đầy đủ thông tin bắt buộc'); return; }
    
    setSubmitting(true);
    try {
      await axiosClient.post('/Staff', {
        ...form,
        storeId: form.storeId ? Number(form.storeId) : null
      });
      toast.success('Thêm nhân viên thành công');
      setShowModal(false);
      fetchStaff();
    } catch { toast.error('Có lỗi xảy ra khi lưu nhân viên'); }
    finally { setSubmitting(false); }
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">👨‍💼 Quản lý Nhân viên</h1>
        <div className="flex gap-2">
          <button onClick={fetchStaff} className="flex items-center gap-2 bg-gray-200 text-gray-700 px-4 py-2 rounded-lg hover:bg-gray-300"><HiOutlineRefresh size={18} /> Làm mới</button>
          <button onClick={handleOpenAdd} className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700"><HiOutlinePlus size={18} /> Thêm nhân viên</button>
        </div>
      </div>

      {loading ? (
        <div className="flex justify-center py-12"><div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div></div>
      ) : (
        <div className="bg-white rounded-xl shadow-sm overflow-hidden border">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 border-b">
              <tr>
                <th className="text-left p-4 font-semibold text-gray-600">ID</th>
                <th className="text-left p-4 font-semibold text-gray-600">Họ và tên</th>
                <th className="text-left p-4 font-semibold text-gray-600">Tài khoản</th>
                <th className="text-left p-4 font-semibold text-gray-600">Vai trò</th>
                <th className="text-left p-4 font-semibold text-gray-600">Cửa hàng</th>
                <th className="text-left p-4 font-semibold text-gray-600">Điện thoại</th>
                <th className="text-left p-4 font-semibold text-gray-600">Trạng thái</th>
                <th className="text-right p-4 font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {staff.map((s) => (
                <tr key={s.staffId} className="border-b hover:bg-gray-50">
                  <td className="p-4 font-mono">#{s.staffId}</td>
                  <td className="p-4 font-bold text-gray-800">{s.fullName}</td>
                  <td className="p-4">{s.username}</td>
                  <td className="p-4">
                    <span className={`px-2 py-1 rounded-md text-xs font-medium ${s.role === 'ADMIN' ? 'bg-purple-100 text-purple-700' : 'bg-blue-100 text-blue-700'}`}>
                      {s.role}
                    </span>
                  </td>
                  <td className="p-4 text-gray-600">{s.storeName || 'Toàn hệ thống'}</td>
                  <td className="p-4">{s.phone}</td>
                  <td className="p-4">
                    <span className={`px-2.5 py-1 rounded-full text-xs font-medium ${s.isActive === 'Y' ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                      {s.isActive === 'Y' ? 'Hoạt động' : 'Đã khóa'}
                    </span>
                  </td>
                  <td className="p-4 text-right">
                    <button onClick={() => handleToggleStatus(s.staffId, s.isActive)} className={`p-2 rounded-lg ${s.isActive === 'Y' ? 'text-red-600 hover:bg-red-50' : 'text-green-600 hover:bg-green-50'}`} title={s.isActive === 'Y' ? 'Khóa tài khoản' : 'Mở khóa'}>
                      {s.isActive === 'Y' ? <HiOutlineLockClosed size={18} /> : <HiOutlineLockOpen size={18} />}
                    </button>
                  </td>
                </tr>
              ))}
              {staff.length === 0 && <tr><td colSpan={8} className="p-8 text-center text-gray-500">Chưa có nhân viên nào</td></tr>}
            </tbody>
          </table>
        </div>
      )}

      {/* Modal Thêm */}
      {showModal && (
        <div className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl w-full max-w-lg overflow-hidden shadow-2xl animate-fade-in-up">
            <div className="p-6 border-b">
              <h2 className="text-xl font-bold text-gray-800">Thêm nhân viên mới</h2>
            </div>
            <form onSubmit={handleSubmit} className="p-6">
              <div className="space-y-4">
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Họ và tên *</label>
                    <input value={form.fullName} onChange={e => setForm({ ...form, fullName: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required />
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Điện thoại</label>
                    <input value={form.phone} onChange={e => setForm({ ...form, phone: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" />
                  </div>
                </div>
                
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Tài khoản đăng nhập *</label>
                    <input value={form.username} onChange={e => setForm({ ...form, username: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required />
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Mật khẩu *</label>
                    <input type="password" value={form.password} onChange={e => setForm({ ...form, password: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required />
                  </div>
                </div>

                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Vai trò</label>
                    <select value={form.role} onChange={e => setForm({ ...form, role: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none">
                      <option value="STAFF">Nhân viên cửa hàng</option>
                      <option value="STORE_MANAGER">Cửa hàng trưởng</option>
                      <option value="ADMIN">Quản trị viên</option>
                    </select>
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Cửa hàng làm việc</label>
                    <select value={form.storeId} onChange={e => setForm({ ...form, storeId: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" disabled={form.role === 'ADMIN'}>
                      <option value="">-- Toàn hệ thống --</option>
                      {stores.map(s => (
                        <option key={s.storeId} value={s.storeId}>{s.name}</option>
                      ))}
                    </select>
                  </div>
                </div>
              </div>
              <div className="mt-8 flex gap-3">
                <button type="button" onClick={() => setShowModal(false)} className="flex-1 px-4 py-2 rounded-lg font-medium bg-gray-100 text-gray-700 hover:bg-gray-200">Hủy</button>
                <button type="submit" disabled={submitting} className="flex-1 px-4 py-2 rounded-lg font-medium bg-blue-600 text-white hover:bg-blue-700 disabled:opacity-50">{submitting ? 'Đang lưu...' : 'Lưu lại'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
