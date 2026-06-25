import { useState, useEffect } from 'react';
import { HiOutlineRefresh, HiOutlineSearch, HiOutlineLockClosed, HiOutlineLockOpen } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import toast from 'react-hot-toast';

interface Customer {
  customerId: number;
  fullName: string;
  phone: string;
  email: string | null;
  loyaltyPoints: number;
  gender: string | null;
  createdAt: string;
  isActive: string;
}

export default function AdminCustomers() {
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');

  const fetchCustomers = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/Customers');
      setCustomers(res.data?.data || []);
    } catch { toast.error('Không thể tải danh sách khách hàng'); }
    finally { setLoading(false); }
  };

  useEffect(() => { fetchCustomers(); }, []);

  const handleToggleStatus = async (id: number, currentStatus: string) => {
    if (!window.confirm(`Bạn có chắc chắn muốn ${currentStatus === 'Y' ? 'khóa' : 'mở khóa'} khách hàng này?`)) return;
    try {
      await axiosClient.patch(`/Customers/${id}/toggle-status`);
      toast.success('Đã cập nhật trạng thái');
      fetchCustomers();
    } catch { toast.error('Có lỗi xảy ra'); }
  };

  const filtered = customers.filter(c => 
    c.fullName.toLowerCase().includes(search.toLowerCase()) || 
    c.phone.includes(search)
  );

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">👥 Quản lý Khách hàng</h1>
        <button onClick={fetchCustomers} className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700"><HiOutlineRefresh size={18} /> Làm mới</button>
      </div>

      <div className="mb-6 relative max-w-md">
        <HiOutlineSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={20} />
        <input value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Tìm theo tên hoặc SĐT..." className="w-full pl-10 pr-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" />
      </div>

      {loading ? (
        <div className="flex justify-center py-12"><div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div></div>
      ) : (
        <div className="bg-white rounded-xl shadow-sm overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 border-b">
              <tr>
                <th className="text-left p-4 font-semibold text-gray-600">ID</th>
                <th className="text-left p-4 font-semibold text-gray-600">Họ và tên</th>
                <th className="text-left p-4 font-semibold text-gray-600">SĐT</th>
                <th className="text-left p-4 font-semibold text-gray-600">Email</th>
                <th className="text-left p-4 font-semibold text-gray-600">Điểm Loyalty</th>
                <th className="text-left p-4 font-semibold text-gray-600">Ngày đăng ký</th>
                <th className="text-left p-4 font-semibold text-gray-600">Trạng thái</th>
                <th className="text-left p-4 font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {filtered.map((c) => (
                <tr key={c.customerId} className="border-b hover:bg-gray-50">
                  <td className="p-4 font-mono">#{c.customerId}</td>
                  <td className="p-4 font-medium">{c.fullName}</td>
                  <td className="p-4">{c.phone}</td>
                  <td className="p-4">{c.email || '—'}</td>
                  <td className="p-4 font-bold text-yellow-600">{c.loyaltyPoints}</td>
                  <td className="p-4 text-gray-500">{new Date(c.createdAt).toLocaleDateString('vi-VN')}</td>
                  <td className="p-4">
                    <span className={`px-2.5 py-1 rounded-full text-xs font-medium ${c.isActive === 'Y' ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                      {c.isActive === 'Y' ? 'Hoạt động' : 'Đã khóa'}
                    </span>
                  </td>
                  <td className="p-4">
                    <button onClick={() => handleToggleStatus(c.customerId, c.isActive)} className={`p-1.5 rounded-lg ${c.isActive === 'Y' ? 'bg-red-100 text-red-600 hover:bg-red-200' : 'bg-green-100 text-green-600 hover:bg-green-200'}`} title={c.isActive === 'Y' ? 'Khóa tài khoản' : 'Mở khóa'}>
                      {c.isActive === 'Y' ? <HiOutlineLockClosed size={16} /> : <HiOutlineLockOpen size={16} />}
                    </button>
                  </td>
                </tr>
              ))}
              {filtered.length === 0 && <tr><td colSpan={8} className="p-8 text-center text-gray-500">Không tìm thấy khách hàng nào</td></tr>}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
