import { useState, useEffect } from 'react';
import { HiOutlinePlus, HiOutlineTrash, HiOutlineLightningBolt, HiOutlineSearch } from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import { formatCurrency, formatDate } from '../../utils/format';

interface FlashSaleItem {
  flashSaleId: number;
  productId: number;
  productName?: string;
  storeId: number;
  storeName?: string;
  discountPct: number;
  startTime: string;
  endTime: string;
  triggeredBy: string;
  lotId: number | null;
  isActive: string;
}

interface ProductOption {
  productId: number;
  name: string;
  unitPrice: number;
  sku: string;
}

interface StoreOption {
  storeId: number;
  name: string;
  address: string;
}

export default function AdminFlashSales() {
  const [flashSales, setFlashSales] = useState<FlashSaleItem[]>([]);
  const [products, setProducts] = useState<ProductOption[]>([]);
  const [stores, setStores] = useState<StoreOption[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [productSearch, setProductSearch] = useState('');
  const [showDropdown, setShowDropdown] = useState(false);
  const [form, setForm] = useState({
    productId: 0,
    storeId: 1,
    discountPct: 20,
    startTime: '',
    endTime: '',
    triggeredBy: 'MANUAL',
    lotId: null as number | null,
  });

  const fetchFlashSales = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/FlashSales', {
        params: { pageSize: 1000 }
      });
      const data = res.data;

      // Fix: parse nested response
      let items: any[] = [];
      if (Array.isArray(data)) {
        items = data;
      } else if (data?.data?.items && Array.isArray(data.data.items)) {
        items = data.data.items;
      } else if (data?.data && Array.isArray(data.data)) {
        items = data.data;
      } else if (data?.items && Array.isArray(data.items)) {
        items = data.items;
      }
      setFlashSales(items);
    } catch (err) {
      console.error('Fetch flash sales error:', err);
      toast.error('Không thể tải danh sách khuyến mãi');
    } finally {
      setLoading(false);
    }
  };

  const fetchProducts = async () => {
    try {
      const res = await axiosClient.get('/Products', { params: { pageSize: 200 } });
      const data = res.data;
      let prods: any[] = [];
      if (data?.data?.items) prods = data.data.items;
      else if (Array.isArray(data?.data)) prods = data.data;
      else if (Array.isArray(data)) prods = data;
      else if (data?.items) prods = data.items;
      setProducts(prods.filter((p: any) => p.isActive === 'Y'));
    } catch {
      console.error('Fetch products error');
    }
  };

  const fetchStores = async () => {
    try {
      const res = await axiosClient.get('/Stores');
      const data = res.data;
      let items: any[] = [];
      if (Array.isArray(data?.data)) items = data.data;
      else if (Array.isArray(data)) items = data;
      else if (data?.data?.items) items = data.data.items;
      setStores(items.filter((s: any) => s.isActive === 'Y'));
    } catch {
      console.error('Fetch stores error');
    }
  };

  useEffect(() => {
    fetchFlashSales();
    fetchProducts();
    fetchStores();
  }, []);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.productId || !form.startTime || !form.endTime) {
      toast.error('Vui lòng nhập đầy đủ thông tin!');
      return;
    }
    try {
      await axiosClient.post('/FlashSales', form);
      toast.success('Đã tạo Flash Sale!');
      setShowForm(false);
      setForm({ productId: 0, storeId: 1, discountPct: 20, startTime: '', endTime: '', triggeredBy: 'MANUAL', lotId: null });
      setProductSearch('');
      fetchFlashSales();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi tạo Flash Sale');
    }
  };

  const handleDelete = async (id: number) => {
    if (!confirm('Xóa Flash Sale này?')) return;
    try {
      await axiosClient.delete(`/FlashSales/${id}`);
      toast.success('Đã xóa Flash Sale!');
      fetchFlashSales();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Không thể xóa Flash Sale');
    }
  };

  const handleToggle = async (item: FlashSaleItem) => {
    const newActive = item.isActive === 'Y' ? 'N' : 'Y';
    try {
      await axiosClient.put(`/FlashSales/${item.flashSaleId}`, {
        isActive: newActive,
      });
      toast.success(newActive === 'Y' ? 'Đã bật Flash Sale' : 'Đã tắt Flash Sale');
      fetchFlashSales();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi cập nhật');
    }
  };

  const getStatusBadge = (item: FlashSaleItem) => {
    if (item.isActive === 'Y') {
      return <span className="px-2 py-1 rounded-full text-xs bg-green-100 text-green-700 animate-pulse">Đang chạy</span>;
    }
    return <span className="px-2 py-1 rounded-full text-xs bg-gray-100 text-gray-600">Tắt</span>;
  };

  // Filter products for dropdown
  const filteredProducts = products.filter(
    (p) =>
      p.name.toLowerCase().includes(productSearch.toLowerCase()) ||
      p.sku.toLowerCase().includes(productSearch.toLowerCase())
  );

  const selectedProduct = products.find((p) => p.productId === form.productId);

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">⚡ Flash Sale</h1>
        <button onClick={() => setShowForm(!showForm)} className="btn-primary flex items-center gap-2">
          <HiOutlinePlus size={20} />
          Tạo Flash Sale
        </button>
      </div>

      {/* Create Form */}
      {showForm && (
        <div className="card mb-6">
          <h3 className="font-semibold text-gray-700 mb-4">➕ Tạo Flash Sale mới</h3>
          <form onSubmit={handleCreate} className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-gray-700 mb-1">Chọn sản phẩm *</label>
              <div className="relative">
                <HiOutlineSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={16} />
                <input
                  type="text"
                  value={form.productId ? (selectedProduct ? `${selectedProduct.name} (${selectedProduct.sku})` : '') : productSearch}
                  onChange={(e) => {
                    setProductSearch(e.target.value);
                    setForm({ ...form, productId: 0 });
                    setShowDropdown(true);
                  }}
                  onFocus={() => {
                    setShowDropdown(true);
                    if (form.productId) {
                      setProductSearch('');
                      setForm({ ...form, productId: 0 });
                    }
                  }}
                  onBlur={() => {
                    // Delay to allow click on dropdown item
                    setTimeout(() => setShowDropdown(false), 200);
                  }}
                  placeholder="Click để chọn sản phẩm..."
                  className="input-field pl-9 cursor-pointer"
                  readOnly={!!form.productId}
                />
                {/* Dropdown */}
                {showDropdown && !form.productId && (
                  <div className="absolute z-20 mt-1 w-full bg-white border border-gray-200 rounded-lg shadow-lg max-h-60 overflow-y-auto">
                    {filteredProducts.length === 0 ? (
                      <div className="p-3 text-sm text-gray-400 text-center">Không tìm thấy sản phẩm</div>
                    ) : (
                      filteredProducts.slice(0, 30).map((p) => (
                        <button
                          key={p.productId}
                          type="button"
                          onMouseDown={(e) => e.preventDefault()}
                          onClick={() => {
                            setForm({ ...form, productId: p.productId });
                            setProductSearch('');
                            setShowDropdown(false);
                          }}
                          className="w-full text-left px-4 py-2.5 hover:bg-blue-50 flex items-center justify-between border-b border-gray-50 last:border-0"
                        >
                          <div>
                            <span className="text-sm font-medium text-gray-800">{p.name}</span>
                            <span className="text-xs text-gray-400 ml-2">({p.sku})</span>
                          </div>
                          <span className="text-sm font-semibold text-blue-600">{formatCurrency(p.unitPrice)}</span>
                        </button>
                      ))
                    )}
                  </div>
                )}
              </div>
              {selectedProduct && (
                <div className="mt-1 text-xs text-green-600">
                  ✅ Đã chọn: {selectedProduct.name} — Giá: {formatCurrency(selectedProduct.unitPrice)}
                </div>
              )}
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Giảm giá (%)</label>
              <input
                type="number"
                value={form.discountPct}
                onChange={(e) => setForm({ ...form, discountPct: Number(e.target.value) })}
                className="input-field"
                min={1}
                max={90}
              />
              {selectedProduct && form.discountPct > 0 && (
                <div className="mt-1 text-xs text-red-500">
                  Giá sale: {formatCurrency(Math.round(selectedProduct.unitPrice * (1 - form.discountPct / 100)))}
                </div>
              )}
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Bắt đầu *</label>
              <input
                type="datetime-local"
                value={form.startTime}
                onChange={(e) => setForm({ ...form, startTime: e.target.value })}
                className="input-field"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Kết thúc *</label>
              <input
                type="datetime-local"
                value={form.endTime}
                onChange={(e) => setForm({ ...form, endTime: e.target.value })}
                className="input-field"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Cửa hàng</label>
              <select
                value={form.storeId}
                onChange={(e) => setForm({ ...form, storeId: Number(e.target.value) })}
                className="input-field"
              >
                {stores.length === 0 ? (
                  <option value={1}>Store #1</option>
                ) : (
                  stores.map((s) => (
                    <option key={s.storeId} value={s.storeId}>
                      {s.name} — {s.address}
                    </option>
                  ))
                )}
              </select>
            </div>
            <div className="md:col-span-3 flex gap-3">
              <button type="submit" className="btn-primary">Tạo Flash Sale</button>
              <button type="button" onClick={() => { setShowForm(false); setProductSearch(''); }} className="btn-secondary">Hủy</button>
            </div>
          </form>
        </div>
      )}

      {/* Flash Sales Table */}
      <div className="card overflow-x-auto">
        {loading ? (
          <div className="text-center py-10">
            <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full mx-auto"></div>
          </div>
        ) : flashSales.length === 0 ? (
          <div className="text-center py-10">
            <HiOutlineLightningBolt size={48} className="mx-auto text-gray-300 mb-3" />
            <p className="text-gray-500">Chưa có Flash Sale nào</p>
          </div>
        ) : (
          <table className="w-full">
            <thead>
              <tr className="border-b border-gray-200">
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">ID</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Sản phẩm</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Giảm giá</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Bắt đầu</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Kết thúc</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Loại</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Trạng thái</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {flashSales.map((item) => (
                <tr key={item.flashSaleId} className="border-b border-gray-100 hover:bg-gray-50">
                  <td className="py-3 px-4 text-sm text-gray-500">{item.flashSaleId}</td>
                  <td className="py-3 px-4 text-sm font-medium text-gray-800">
                    {item.productName || `Product #${item.productId}`}
                  </td>
                  <td className="py-3 px-4 text-center">
                    <span className="px-3 py-1 rounded-full text-sm font-bold bg-red-100 text-red-700">
                      -{item.discountPct}%
                    </span>
                  </td>
                  <td className="py-3 px-4 text-sm text-gray-600">{formatDate(item.startTime)}</td>
                  <td className="py-3 px-4 text-sm text-gray-600">{formatDate(item.endTime)}</td>
                  <td className="py-3 px-4 text-center">
                    <span className={`px-2 py-1 rounded-full text-xs ${item.triggeredBy === 'AUTO' ? 'bg-purple-100 text-purple-700' : 'bg-blue-100 text-blue-700'}`}>
                      {item.triggeredBy}
                    </span>
                  </td>
                  <td className="py-3 px-4 text-center">{getStatusBadge(item)}</td>
                  <td className="py-3 px-4">
                    <div className="flex items-center justify-center gap-2">
                      <button
                        onClick={() => handleToggle(item)}
                        className={`px-3 py-1 text-xs rounded-lg ${item.isActive === 'Y' ? 'bg-orange-50 text-orange-600 hover:bg-orange-100' : 'bg-blue-50 text-blue-600 hover:bg-blue-100'}`}
                      >
                        {item.isActive === 'Y' ? 'Tắt' : 'Bật'}
                      </button>
                      <button
                        onClick={() => handleDelete(item.flashSaleId)}
                        className="p-2 text-red-600 hover:bg-red-50 rounded-lg"
                      >
                        <HiOutlineTrash size={16} />
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}
