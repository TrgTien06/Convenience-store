import { useState, useEffect } from 'react';
import { HiOutlineRefresh, HiOutlinePlus, HiOutlinePencilAlt, HiOutlineTrash } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import toast from 'react-hot-toast';

interface Store {
  storeId: number;
  name: string;
  address: string;
  phone: string | null;
  lat: number | null;
  lng: number | null;
  openTime: string | null;
  closeTime: string | null;
  isActive: string;
}

export default function AdminStores() {
  const [stores, setStores] = useState<Store[]>([]);
  const [loading, setLoading] = useState(true);
  
  // Modal State
  const [showModal, setShowModal] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [currentStoreId, setCurrentStoreId] = useState<number | null>(null);
  const [form, setForm] = useState({ name: '', address: '', phone: '', openTime: '06:00', closeTime: '22:00' });
  const [submitting, setSubmitting] = useState(false);

  const fetchStores = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/Stores');
      setStores(res.data?.data || []);
    } catch { toast.error('Không thể tải danh sách cửa hàng'); }
    finally { setLoading(false); }
  };

  useEffect(() => { fetchStores(); }, []);

  const handleOpenAdd = () => {
    setForm({ name: '', address: '', phone: '', openTime: '06:00', closeTime: '22:00' });
    setIsEditing(false);
    setCurrentStoreId(null);
    setShowModal(true);
  };

  const handleOpenEdit = (store: Store) => {
    setForm({
      name: store.name,
      address: store.address,
      phone: store.phone || '',
      openTime: store.openTime || '',
      closeTime: store.closeTime || ''
    });
    setIsEditing(true);
    setCurrentStoreId(store.storeId);
    setShowModal(true);
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm('Bạn có chắc chắn muốn xóa cửa hàng này? (Sẽ bị ẩn thay vì xóa cứng)')) return;
    try {
      await axiosClient.delete(`/Stores/${id}`);
      toast.success('Xóa cửa hàng thành công');
      fetchStores();
    } catch { toast.error('Lỗi khi xóa cửa hàng'); }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.name.trim() || !form.address.trim()) { toast.error('Vui lòng nhập tên và địa chỉ'); return; }
    
    setSubmitting(true);
    try {
      if (isEditing && currentStoreId) {
        await axiosClient.put(`/Stores/${currentStoreId}`, form);
        toast.success('Cập nhật cửa hàng thành công');
      } else {
        await axiosClient.post('/Stores', form);
        toast.success('Thêm cửa hàng mới thành công');
      }
      setShowModal(false);
      fetchStores();
    } catch { toast.error('Có lỗi xảy ra khi lưu cửa hàng'); }
    finally { setSubmitting(false); }
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">🏪 Quản lý Cửa hàng</h1>
        <div className="flex gap-2">
          <button onClick={fetchStores} className="flex items-center gap-2 bg-gray-200 text-gray-700 px-4 py-2 rounded-lg hover:bg-gray-300"><HiOutlineRefresh size={18} /> Làm mới</button>
          <button onClick={handleOpenAdd} className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700"><HiOutlinePlus size={18} /> Thêm cửa hàng</button>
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
                <th className="text-left p-4 font-semibold text-gray-600">Tên cửa hàng</th>
                <th className="text-left p-4 font-semibold text-gray-600">Địa chỉ</th>
                <th className="text-left p-4 font-semibold text-gray-600">Điện thoại</th>
                <th className="text-left p-4 font-semibold text-gray-600">Giờ HĐ</th>
                <th className="text-right p-4 font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {stores.map((s) => (
                <tr key={s.storeId} className="border-b hover:bg-gray-50">
                  <td className="p-4 font-mono">#{s.storeId}</td>
                  <td className="p-4 font-bold text-gray-800">{s.name}</td>
                  <td className="p-4 text-gray-600">{s.address}</td>
                  <td className="p-4">{s.phone || '—'}</td>
                  <td className="p-4"><span className="px-2 py-1 bg-green-100 text-green-700 rounded-md text-xs font-medium">{s.openTime} - {s.closeTime}</span></td>
                  <td className="p-4 text-right">
                    <button onClick={() => handleOpenEdit(s)} className="p-2 text-blue-600 hover:bg-blue-50 rounded-lg mr-2"><HiOutlinePencilAlt size={18} /></button>
                    <button onClick={() => handleDelete(s.storeId)} className="p-2 text-red-600 hover:bg-red-50 rounded-lg"><HiOutlineTrash size={18} /></button>
                  </td>
                </tr>
              ))}
              {stores.length === 0 && <tr><td colSpan={6} className="p-8 text-center text-gray-500">Chưa có cửa hàng nào</td></tr>}
            </tbody>
          </table>
        </div>
      )}

      {/* Modal Thêm/Sửa */}
      {showModal && (
        <div className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl w-full max-w-lg overflow-hidden shadow-2xl animate-fade-in-up">
            <div className="p-6 border-b">
              <h2 className="text-xl font-bold text-gray-800">{isEditing ? 'Sửa cửa hàng' : 'Thêm cửa hàng mới'}</h2>
            </div>
            <form onSubmit={handleSubmit} className="p-6">
              <div className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Tên cửa hàng *</label>
                  <input value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Địa chỉ *</label>
                  <textarea value={form.address} onChange={e => setForm({ ...form, address: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none resize-none" rows={2} required />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Điện thoại</label>
                  <input value={form.phone} onChange={e => setForm({ ...form, phone: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" />
                </div>
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Giờ mở cửa</label>
                    <input type="time" value={form.openTime} onChange={e => setForm({ ...form, openTime: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" />
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Giờ đóng cửa</label>
                    <input type="time" value={form.closeTime} onChange={e => setForm({ ...form, closeTime: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" />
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
