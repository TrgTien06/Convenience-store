import { useState, useEffect } from 'react';
import { HiOutlineTicket, HiOutlinePlus, HiOutlinePencil, HiOutlineTrash } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import { formatCurrency } from '../../utils/format';
import toast from 'react-hot-toast';

interface Coupon {
  couponId: number;
  code: string;
  description: string;
  discountType: string;
  discountValue: number;
  minOrderAmount?: number;
  maxDiscountAmount?: number;
  maxUsage: number;
  currentUsage: number;
  maxUsagePerCustomer?: number;
  categoryId?: number;
  categoryName?: string;
  productId?: number;
  productName?: string;
  startDate: string;
  endDate: string;
  isActive: string;
  isValid: boolean;
}

interface CouponForm {
  code: string;
  description: string;
  discountType: string;
  discountValue: number;
  minOrderAmount?: number;
  maxDiscountAmount?: number;
  maxUsage: number;
  maxUsagePerCustomer?: number;
  categoryId?: number;
  productId?: number;
  startDate: string;
  endDate: string;
}

const defaultForm: CouponForm = {
  code: '',
  description: '',
  discountType: 'PERCENT',
  discountValue: 10,
  minOrderAmount: 0,
  maxDiscountAmount: undefined,
  maxUsage: 100,
  maxUsagePerCustomer: 1,
  startDate: new Date().toISOString().split('T')[0],
  endDate: new Date(Date.now() + 30 * 86400000).toISOString().split('T')[0],
};

export default function AdminCoupons() {
  const [coupons, setCoupons] = useState<Coupon[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<number | null>(null);
  const [form, setForm] = useState<CouponForm>(defaultForm);

  const fetchCoupons = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/Coupons');
      const data = res.data?.data || res.data || [];
      setCoupons(Array.isArray(data) ? data : []);
    } catch { /* ignore */ }
    setLoading(false);
  };

  useEffect(() => { fetchCoupons(); }, []);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload = { ...form, startDate: new Date(form.startDate).toISOString(), endDate: new Date(form.endDate).toISOString() };
      if (editing) {
        await axiosClient.put(`/Coupons/${editing}`, payload);
        toast.success('Cập nhật mã giảm giá thành công!');
      } else {
        await axiosClient.post('/Coupons', payload);
        toast.success('Tạo mã giảm giá thành công!');
      }
      setShowModal(false);
      setEditing(null);
      setForm(defaultForm);
      fetchCoupons();
    } catch (err: any) {
      toast.error(err?.response?.data?.message || 'Có lỗi xảy ra');
    }
  };

  const handleEdit = (coupon: Coupon) => {
    setEditing(coupon.couponId);
    setForm({
      code: coupon.code,
      description: coupon.description,
      discountType: coupon.discountType,
      discountValue: coupon.discountValue,
      minOrderAmount: coupon.minOrderAmount,
      maxDiscountAmount: coupon.maxDiscountAmount,
      maxUsage: coupon.maxUsage,
      maxUsagePerCustomer: coupon.maxUsagePerCustomer,
      categoryId: coupon.categoryId,
      productId: coupon.productId,
      startDate: coupon.startDate?.split('T')[0] || '',
      endDate: coupon.endDate?.split('T')[0] || '',
    });
    setShowModal(true);
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Bạn có chắc muốn xóa mã giảm giá này?')) return;
    try {
      await axiosClient.delete(`/Coupons/${id}`);
      toast.success('Đã xóa mã giảm giá');
      fetchCoupons();
    } catch { toast.error('Lỗi khi xóa'); }
  };

  const getStatusBadge = (coupon: Coupon) => {
    const now = new Date();
    const start = new Date(coupon.startDate);
    const end = new Date(coupon.endDate);
    if (coupon.isActive !== 'Y') return <span className="px-2 py-1 rounded-full text-xs font-medium bg-gray-100 text-gray-600">Vô hiệu</span>;
    if (now < start) return <span className="px-2 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-700">Sắp tới</span>;
    if (now > end) return <span className="px-2 py-1 rounded-full text-xs font-medium bg-red-100 text-red-700">Hết hạn</span>;
    if (coupon.currentUsage >= coupon.maxUsage) return <span className="px-2 py-1 rounded-full text-xs font-medium bg-orange-100 text-orange-700">Hết lượt</span>;
    return <span className="px-2 py-1 rounded-full text-xs font-medium bg-green-100 text-green-700">Đang hoạt động</span>;
  };

  if (loading) {
    return <div className="flex items-center justify-center h-64"><div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div></div>;
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">🎫 Quản lý Mã giảm giá</h1>
        <button onClick={() => { setEditing(null); setForm(defaultForm); setShowModal(true); }}
          className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700 transition-colors">
          <HiOutlinePlus size={20} /> Thêm mã
        </button>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4 mb-6">
        {[
          { label: 'Tổng mã', value: coupons.length, color: 'bg-blue-500' },
          { label: 'Đang hoạt động', value: coupons.filter(c => c.isValid).length, color: 'bg-green-500' },
          { label: 'Hết hạn', value: coupons.filter(c => new Date(c.endDate) < new Date()).length, color: 'bg-red-500' },
          { label: 'Tổng lượt dùng', value: coupons.reduce((s, c) => s + c.currentUsage, 0), color: 'bg-purple-500' },
        ].map((stat) => (
          <div key={stat.label} className="card flex items-center gap-4">
            <div className={`${stat.color} p-3 rounded-lg text-white`}><HiOutlineTicket size={24} /></div>
            <div>
              <p className="text-sm text-gray-500">{stat.label}</p>
              <p className="text-xl font-bold text-gray-800">{stat.value}</p>
            </div>
          </div>
        ))}
      </div>

      {/* Table */}
      <div className="card overflow-x-auto">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-200">
              <th className="text-left py-3 px-3 text-sm font-semibold text-gray-600">Mã</th>
              <th className="text-left py-3 px-3 text-sm font-semibold text-gray-600">Mô tả</th>
              <th className="text-center py-3 px-3 text-sm font-semibold text-gray-600">Loại</th>
              <th className="text-right py-3 px-3 text-sm font-semibold text-gray-600">Giá trị</th>
              <th className="text-center py-3 px-3 text-sm font-semibold text-gray-600">Sử dụng</th>
              <th className="text-center py-3 px-3 text-sm font-semibold text-gray-600">Thời hạn</th>
              <th className="text-center py-3 px-3 text-sm font-semibold text-gray-600">Trạng thái</th>
              <th className="text-center py-3 px-3 text-sm font-semibold text-gray-600">Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {coupons.map((coupon) => (
              <tr key={coupon.couponId} className="border-b border-gray-100 hover:bg-gray-50">
                <td className="py-3 px-3">
                  <span className="font-mono font-bold text-blue-600 bg-blue-50 px-2 py-1 rounded">{coupon.code}</span>
                </td>
                <td className="py-3 px-3 text-sm text-gray-700 max-w-[200px] truncate">{coupon.description}</td>
                <td className="py-3 px-3 text-center text-sm">
                  {coupon.discountType === 'PERCENT' ? '📊 Phần trăm' : '💰 Cố định'}
                </td>
                <td className="py-3 px-3 text-right text-sm font-medium text-green-600">
                  {coupon.discountType === 'PERCENT' ? `${coupon.discountValue}%` : formatCurrency(coupon.discountValue)}
                  {coupon.maxDiscountAmount && <div className="text-xs text-gray-400">Max: {formatCurrency(coupon.maxDiscountAmount)}</div>}
                </td>
                <td className="py-3 px-3 text-center text-sm">
                  <span className="font-medium">{coupon.currentUsage}</span>
                  <span className="text-gray-400">/{coupon.maxUsage}</span>
                  <div className="w-full bg-gray-200 rounded-full h-1.5 mt-1">
                    <div className="bg-blue-500 h-1.5 rounded-full" style={{ width: `${Math.min((coupon.currentUsage / coupon.maxUsage) * 100, 100)}%` }}></div>
                  </div>
                </td>
                <td className="py-3 px-3 text-center text-xs text-gray-500">
                  <div>{new Date(coupon.startDate).toLocaleDateString('vi-VN')}</div>
                  <div>→ {new Date(coupon.endDate).toLocaleDateString('vi-VN')}</div>
                </td>
                <td className="py-3 px-3 text-center">{getStatusBadge(coupon)}</td>
                <td className="py-3 px-3 text-center">
                  <div className="flex items-center justify-center gap-2">
                    <button onClick={() => handleEdit(coupon)} className="p-1.5 text-blue-600 hover:bg-blue-50 rounded"><HiOutlinePencil size={16} /></button>
                    <button onClick={() => handleDelete(coupon.couponId)} className="p-1.5 text-red-600 hover:bg-red-50 rounded"><HiOutlineTrash size={16} /></button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {coupons.length === 0 && <p className="text-center text-gray-500 py-8">Chưa có mã giảm giá nào</p>}
      </div>

      {/* Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl p-6 w-full max-w-lg max-h-[90vh] overflow-y-auto">
            <h2 className="text-lg font-bold mb-4">{editing ? '✏️ Sửa mã giảm giá' : '➕ Tạo mã giảm giá mới'}</h2>
            <form onSubmit={handleSubmit} className="space-y-4">
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Mã code</label>
                  <input type="text" value={form.code} onChange={e => setForm({ ...form, code: e.target.value.toUpperCase() })}
                    className="w-full border rounded-lg px-3 py-2 text-sm" required placeholder="VD: SAVE20K" />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Loại giảm giá</label>
                  <select value={form.discountType} onChange={e => setForm({ ...form, discountType: e.target.value })}
                    className="w-full border rounded-lg px-3 py-2 text-sm">
                    <option value="PERCENT">Phần trăm (%)</option>
                    <option value="FIXED">Số tiền cố định (đ)</option>
                  </select>
                </div>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Mô tả</label>
                <input type="text" value={form.description} onChange={e => setForm({ ...form, description: e.target.value })}
                  className="w-full border rounded-lg px-3 py-2 text-sm" required />
              </div>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Giá trị ({form.discountType === 'PERCENT' ? '%' : 'đ'})
                  </label>
                  <input type="number" value={form.discountValue} onChange={e => setForm({ ...form, discountValue: +e.target.value })}
                    className="w-full border rounded-lg px-3 py-2 text-sm" required min={0} />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Giảm tối đa (đ)</label>
                  <input type="number" value={form.maxDiscountAmount || ''} onChange={e => setForm({ ...form, maxDiscountAmount: e.target.value ? +e.target.value : undefined })}
                    className="w-full border rounded-lg px-3 py-2 text-sm" placeholder="Không giới hạn" />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Đơn tối thiểu (đ)</label>
                  <input type="number" value={form.minOrderAmount || ''} onChange={e => setForm({ ...form, minOrderAmount: e.target.value ? +e.target.value : undefined })}
                    className="w-full border rounded-lg px-3 py-2 text-sm" />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Tổng lượt sử dụng</label>
                  <input type="number" value={form.maxUsage} onChange={e => setForm({ ...form, maxUsage: +e.target.value })}
                    className="w-full border rounded-lg px-3 py-2 text-sm" required min={1} />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Ngày bắt đầu</label>
                  <input type="date" value={form.startDate} onChange={e => setForm({ ...form, startDate: e.target.value })}
                    className="w-full border rounded-lg px-3 py-2 text-sm" required />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Ngày kết thúc</label>
                  <input type="date" value={form.endDate} onChange={e => setForm({ ...form, endDate: e.target.value })}
                    className="w-full border rounded-lg px-3 py-2 text-sm" required />
                </div>
              </div>
              <div className="flex gap-3 pt-2">
                <button type="submit" className="flex-1 bg-blue-600 text-white py-2 rounded-lg hover:bg-blue-700 transition-colors font-medium">
                  {editing ? 'Cập nhật' : 'Tạo mới'}
                </button>
                <button type="button" onClick={() => { setShowModal(false); setEditing(null); }}
                  className="flex-1 bg-gray-100 text-gray-700 py-2 rounded-lg hover:bg-gray-200 transition-colors font-medium">
                  Hủy
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
