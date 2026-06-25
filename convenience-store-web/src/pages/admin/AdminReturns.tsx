import { useState, useEffect } from 'react';
import { HiOutlineRefresh, HiOutlineSearch, HiOutlineCheck, HiOutlineX } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import { formatCurrency } from '../../utils/format';
import useAuthStore from '../../stores/authStore';
import toast from 'react-hot-toast';

interface ReturnItem {
  returnId: number;
  orderId: number;
  orderItemId: number;
  customerId: number;
  customerName: string;
  productName: string;
  reason: string;
  quantityReturn: number;
  status: string;
  resolution: string | null;
  refundAmount: number | null;
  approvedBy: number | null;
  approvedByName: string | null;
  createdAt: string;
  resolvedAt: string | null;
}

const statusMap: Record<string, { label: string; color: string; bg: string }> = {
  PENDING: { label: 'Chờ duyệt', color: 'text-yellow-700', bg: 'bg-yellow-100' },
  APPROVED: { label: 'Đã duyệt', color: 'text-green-700', bg: 'bg-green-100' },
  REJECTED: { label: 'Từ chối', color: 'text-red-700', bg: 'bg-red-100' },
};

export default function AdminReturns() {
  const [returns, setReturns] = useState<ReturnItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [filterStatus, setFilterStatus] = useState('ALL');
  const [search, setSearch] = useState('');
  const { user } = useAuthStore();

  const fetchReturns = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/Returns');
      setReturns(res.data?.data || []);
    } catch { toast.error('Không thể tải danh sách trả hàng'); }
    finally { setLoading(false); }
  };

  useEffect(() => { fetchReturns(); }, []);

  const handleApprove = async (id: number, approved: boolean) => {
    const resolution = approved ? 'Đã duyệt hoàn tiền' : prompt('Lý do từ chối:');
    if (!approved && !resolution) return;
    try {
      await axiosClient.patch(`/Returns/${id}/approve`, { approved, resolution, staffId: user?.userId || 0 });
      toast.success(approved ? 'Đã duyệt trả hàng' : 'Đã từ chối trả hàng');
      fetchReturns();
    } catch { toast.error('Có lỗi xảy ra'); }
  };

  const filtered = returns.filter(r => {
    if (filterStatus !== 'ALL' && r.status !== filterStatus) return false;
    if (search && !r.customerName?.toLowerCase().includes(search.toLowerCase()) && !r.productName?.toLowerCase().includes(search.toLowerCase())) return false;
    return true;
  });

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">🔄 Quản lý Trả hàng</h1>
        <button onClick={fetchReturns} className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700"><HiOutlineRefresh size={18} /> Làm mới</button>
      </div>

      <div className="flex gap-4 mb-6">
        <div className="relative flex-1">
          <HiOutlineSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={20} />
          <input value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Tìm theo khách hàng hoặc sản phẩm..." className="w-full pl-10 pr-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" />
        </div>
        <select value={filterStatus} onChange={(e) => setFilterStatus(e.target.value)} className="border rounded-lg px-4 py-2 focus:ring-2 focus:ring-blue-500 outline-none">
          <option value="ALL">Tất cả</option>
          <option value="PENDING">Chờ duyệt</option>
          <option value="APPROVED">Đã duyệt</option>
          <option value="REJECTED">Từ chối</option>
        </select>
      </div>

      {loading ? (
        <div className="flex justify-center py-12"><div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div></div>
      ) : (
        <div className="bg-white rounded-xl shadow-sm overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 border-b">
              <tr>
                <th className="text-left p-4 font-semibold text-gray-600">ID</th>
                <th className="text-left p-4 font-semibold text-gray-600">Khách hàng</th>
                <th className="text-left p-4 font-semibold text-gray-600">Sản phẩm</th>
                <th className="text-left p-4 font-semibold text-gray-600">SL trả</th>
                <th className="text-left p-4 font-semibold text-gray-600">Lý do</th>
                <th className="text-left p-4 font-semibold text-gray-600">Trạng thái</th>
                <th className="text-left p-4 font-semibold text-gray-600">Hoàn tiền</th>
                <th className="text-left p-4 font-semibold text-gray-600">Ngày tạo</th>
                <th className="text-left p-4 font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {filtered.map((r) => {
                const st = statusMap[r.status] || { label: r.status, color: 'text-gray-700', bg: 'bg-gray-100' };
                return (
                  <tr key={r.returnId} className="border-b hover:bg-gray-50">
                    <td className="p-4 font-mono">#{r.returnId}</td>
                    <td className="p-4">{r.customerName}</td>
                    <td className="p-4 font-medium">{r.productName}</td>
                    <td className="p-4">{r.quantityReturn}</td>
                    <td className="p-4 max-w-48 truncate" title={r.reason}>{r.reason}</td>
                    <td className="p-4"><span className={`px-2 py-1 rounded-full text-xs font-medium ${st.bg} ${st.color}`}>{st.label}</span></td>
                    <td className="p-4">{r.refundAmount ? formatCurrency(r.refundAmount) : '—'}</td>
                    <td className="p-4 text-gray-500">{new Date(r.createdAt).toLocaleDateString('vi-VN')}</td>
                    <td className="p-4">
                      {r.status === 'PENDING' && (
                        <div className="flex gap-2">
                          <button onClick={() => handleApprove(r.returnId, true)} className="p-1.5 bg-green-100 text-green-600 rounded-lg hover:bg-green-200" title="Duyệt"><HiOutlineCheck size={16} /></button>
                          <button onClick={() => handleApprove(r.returnId, false)} className="p-1.5 bg-red-100 text-red-600 rounded-lg hover:bg-red-200" title="Từ chối"><HiOutlineX size={16} /></button>
                        </div>
                      )}
                      {r.status !== 'PENDING' && <span className="text-xs text-gray-400">{r.approvedByName || '—'}</span>}
                    </td>
                  </tr>
                );
              })}
              {filtered.length === 0 && (
                <tr><td colSpan={9} className="p-8 text-center text-gray-500">Không có yêu cầu trả hàng nào</td></tr>
              )}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
