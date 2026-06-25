import { useState, useEffect } from 'react';
import { HiOutlineRefresh, HiOutlinePlus, HiOutlineTrash, HiExclamation } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import toast from 'react-hot-toast';
import { formatDate } from '../../utils/format';

interface ProductLot {
  lotId: number;
  lotNumber: string;
  productId: number;
  productName: string;
  storeId: number;
  storeName: string;
  mfgDate: string | null;
  expDate: string;
  quantity: number;
  remainingQty: number;
  importDate: string;
  daysUntilExpiry: number;
  isExpiringSoon: boolean;
  isExpired: boolean;
}

export default function AdminProductLots() {
  const [lots, setLots] = useState<ProductLot[]>([]);
  const [loading, setLoading] = useState(true);
  const [filterStore, setFilterStore] = useState<string>('');
  
  // Dependencies for form
  const [stores, setStores] = useState<{storeId: number, name: string}[]>([]);
  const [products, setProducts] = useState<{productId: number, name: string}[]>([]);

  // Modal State
  const [showModal, setShowModal] = useState(false);
  const [form, setForm] = useState({ productId: '', storeId: '', lotNumber: '', mfgDate: '', expDate: '', quantity: 10 });
  const [submitting, setSubmitting] = useState(false);

  const fetchData = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/ProductLots', { params: { storeId: filterStore || undefined } });
      setLots(res.data?.data || []);
    } catch { toast.error('Không thể tải danh sách lô hàng'); }
    finally { setLoading(false); }
  };

  const fetchDependencies = async () => {
    try {
      const [resStores, resProducts] = await Promise.all([
        axiosClient.get('/Stores'),
        axiosClient.get('/Products')
      ]);
      setStores(resStores.data?.data || []);
      
      const prods = resProducts.data;
      setProducts(Array.isArray(prods) ? prods : prods?.data || prods?.items || []);
    } catch { console.error('Lỗi tải danh mục'); }
  };

  useEffect(() => { 
    fetchData(); 
  }, [filterStore]);

  useEffect(() => {
    fetchDependencies();
  }, []);

  const handleOpenAdd = () => {
    setForm({ 
      productId: products.length > 0 ? products[0].productId.toString() : '', 
      storeId: stores.length > 0 ? stores[0].storeId.toString() : '', 
      lotNumber: `LOT-${new Date().getTime().toString().slice(-6)}`, 
      mfgDate: '', 
      expDate: '', 
      quantity: 10 
    });
    setShowModal(true);
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm('Bạn có chắc chắn muốn xóa lô hàng này?')) return;
    try {
      await axiosClient.delete(`/ProductLots/${id}`);
      toast.success('Xóa lô hàng thành công');
      fetchData();
    } catch { toast.error('Lỗi khi xóa lô hàng'); }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.productId || !form.storeId || !form.lotNumber || !form.expDate) { 
      toast.error('Vui lòng nhập đầy đủ thông tin bắt buộc'); 
      return; 
    }
    
    setSubmitting(true);
    try {
      await axiosClient.post('/ProductLots', {
        ...form,
        productId: Number(form.productId),
        storeId: Number(form.storeId),
        mfgDate: form.mfgDate || null
      });
      toast.success('Thêm lô hàng thành công');
      setShowModal(false);
      fetchData();
    } catch { toast.error('Có lỗi xảy ra khi lưu lô hàng'); }
    finally { setSubmitting(false); }
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">📦 Quản lý Lô hàng (HSD)</h1>
        <div className="flex gap-2">
          <button onClick={fetchData} className="flex items-center gap-2 bg-gray-200 text-gray-700 px-4 py-2 rounded-lg hover:bg-gray-300"><HiOutlineRefresh size={18} /> Làm mới</button>
          <button onClick={handleOpenAdd} className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700"><HiOutlinePlus size={18} /> Nhập lô mới</button>
        </div>
      </div>

      <div className="mb-6 flex gap-4">
        <select value={filterStore} onChange={(e) => setFilterStore(e.target.value)} className="border rounded-lg px-4 py-2 focus:ring-2 focus:ring-blue-500 outline-none w-64">
          <option value="">Tất cả cửa hàng</option>
          {stores.map(s => (
            <option key={s.storeId} value={s.storeId}>{s.name}</option>
          ))}
        </select>
      </div>

      {loading ? (
        <div className="flex justify-center py-12"><div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div></div>
      ) : (
        <div className="bg-white rounded-xl shadow-sm overflow-hidden border">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 border-b">
              <tr>
                <th className="text-left p-4 font-semibold text-gray-600">Mã lô</th>
                <th className="text-left p-4 font-semibold text-gray-600">Sản phẩm</th>
                <th className="text-left p-4 font-semibold text-gray-600">Cửa hàng</th>
                <th className="text-left p-4 font-semibold text-gray-600">Số lượng (Còn lại/Tổng)</th>
                <th className="text-left p-4 font-semibold text-gray-600">Hạn sử dụng</th>
                <th className="text-left p-4 font-semibold text-gray-600">Cảnh báo</th>
                <th className="text-right p-4 font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {lots.map((l) => (
                <tr key={l.lotId} className={`border-b hover:bg-gray-50 ${l.isExpired ? 'bg-red-50' : l.isExpiringSoon ? 'bg-yellow-50' : ''}`}>
                  <td className="p-4 font-mono font-medium">{l.lotNumber}</td>
                  <td className="p-4 font-bold text-gray-800">{l.productName}</td>
                  <td className="p-4 text-gray-600">{l.storeName}</td>
                  <td className="p-4">
                    <span className="font-bold text-blue-600">{l.remainingQty}</span> / {l.quantity}
                  </td>
                  <td className="p-4 font-medium">
                    {formatDate(l.expDate).split(' ')[0]}
                  </td>
                  <td className="p-4">
                    {l.isExpired ? (
                      <span className="flex items-center gap-1 text-red-600 font-bold text-xs"><HiExclamation size={16}/> ĐÃ HẾT HẠN</span>
                    ) : l.isExpiringSoon ? (
                      <span className="flex items-center gap-1 text-yellow-600 font-bold text-xs"><HiExclamation size={16}/> Sắp hết hạn ({l.daysUntilExpiry} ngày)</span>
                    ) : (
                      <span className="text-green-600 text-xs font-medium">Còn {l.daysUntilExpiry} ngày</span>
                    )}
                  </td>
                  <td className="p-4 text-right">
                    <button onClick={() => handleDelete(l.lotId)} className="p-2 text-red-600 hover:bg-red-100 rounded-lg"><HiOutlineTrash size={18} /></button>
                  </td>
                </tr>
              ))}
              {lots.length === 0 && <tr><td colSpan={7} className="p-8 text-center text-gray-500">Chưa có lô hàng nào</td></tr>}
            </tbody>
          </table>
        </div>
      )}

      {/* Modal Thêm Lô Hàng */}
      {showModal && (
        <div className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl w-full max-w-lg overflow-hidden shadow-2xl animate-fade-in-up">
            <div className="p-6 border-b">
              <h2 className="text-xl font-bold text-gray-800">Nhập lô hàng mới</h2>
            </div>
            <form onSubmit={handleSubmit} className="p-6">
              <div className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Mã lô (Lot Number) *</label>
                  <input value={form.lotNumber} onChange={e => setForm({ ...form, lotNumber: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none font-mono" required />
                </div>
                
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Cửa hàng nhập *</label>
                    <select value={form.storeId} onChange={e => setForm({ ...form, storeId: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required>
                      {stores.map(s => <option key={s.storeId} value={s.storeId}>{s.name}</option>)}
                    </select>
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Sản phẩm *</label>
                    <select value={form.productId} onChange={e => setForm({ ...form, productId: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required>
                      {products.map(p => <option key={p.productId} value={p.productId}>{p.name}</option>)}
                    </select>
                  </div>
                </div>

                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Số lượng *</label>
                    <input type="number" min="1" value={form.quantity} onChange={e => setForm({ ...form, quantity: Number(e.target.value) })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required />
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Hạn sử dụng (EXP) *</label>
                    <input type="date" value={form.expDate} onChange={e => setForm({ ...form, expDate: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" required />
                  </div>
                </div>
                
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Ngày sản xuất (MFG) - Tùy chọn</label>
                  <input type="date" value={form.mfgDate} onChange={e => setForm({ ...form, mfgDate: e.target.value })} className="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 outline-none" />
                </div>
              </div>
              <div className="mt-8 flex gap-3">
                <button type="button" onClick={() => setShowModal(false)} className="flex-1 px-4 py-2 rounded-lg font-medium bg-gray-100 text-gray-700 hover:bg-gray-200">Hủy</button>
                <button type="submit" disabled={submitting} className="flex-1 px-4 py-2 rounded-lg font-medium bg-blue-600 text-white hover:bg-blue-700 disabled:opacity-50">{submitting ? 'Đang lưu...' : 'Nhập lô hàng'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
