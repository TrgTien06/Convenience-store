import { useState, useEffect } from 'react';
import { HiOutlinePlus, HiOutlineExclamation } from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import type { Store } from '../../types';
import { formatNumber } from '../../utils/format';

interface InventoryItem {
  inventoryId: number;
  productId: number;
  productName?: string;
  storeId: number;
  storeName?: string;
  quantity: number;
  lowStockThreshold: number;
  lastUpdated: string;
}

export default function AdminInventory() {
  const [inventory, setInventory] = useState<InventoryItem[]>([]);
  const [stores, setStores] = useState<Store[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedStore, setSelectedStore] = useState<number | null>(null);
  const [showAddForm, setShowAddForm] = useState(false);
  const [addForm, setAddForm] = useState({
    productId: 0,
    storeId: 1,
    quantity: 0,
    lowStockThreshold: 10,
  });

  const fetchInventory = async () => {
    setLoading(true);
    try {
      const params: any = {};
      if (selectedStore) params.storeId = selectedStore;

      const res = await axiosClient.get('/Inventory', { 
        params: { ...params, pageSize: 1000 } 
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
      setInventory(items);
    } catch (err) {
      console.error('Fetch inventory error:', err);
      toast.error('Không thể tải dữ liệu tồn kho!');
    } finally {
      setLoading(false);
    }
  };

const fetchStores = async () => {
    try {
      const res = await axiosClient.get('/Stores');
      const data = res.data;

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
      setStores(items);
    } catch { /* ignore */ }
  };

  useEffect(() => {
    fetchInventory();
    fetchStores();
  }, []);

  useEffect(() => {
    fetchInventory();
  }, [selectedStore]);

  const handleAddInventory = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!addForm.productId || !addForm.storeId) {
      toast.error('Vui lòng chọn sản phẩm và cửa hàng!');
      return;
    }
    try {
      await axiosClient.post('/Inventory', addForm);
      toast.success('Đã thêm tồn kho!');
      setShowAddForm(false);
      setAddForm({ productId: 0, storeId: 1, quantity: 0, lowStockThreshold: 10 });
      fetchInventory();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi thêm tồn kho');
    }
  };

  const handleUpdateQuantity = async (item: InventoryItem, newQty: number) => {
    try {
      await axiosClient.put(`/Inventory/${item.inventoryId}`, {
        ...item,
        quantity: newQty,
      });
      toast.success('Đã cập nhật số lượng!');
      fetchInventory();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi cập nhật số lượng');
    }
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">📦 Quản lý tồn kho</h1>
        <button
          onClick={() => setShowAddForm(!showAddForm)}
          className="btn-primary flex items-center gap-2"
        >
          <HiOutlinePlus size={20} />
          Nhập kho
        </button>
      </div>

      {/* Store Filter */}
      <div className="card mb-6">
        <div className="flex items-center gap-4">
          <label className="text-sm font-medium text-gray-700">Cửa hàng:</label>
          <select
            value={selectedStore || ''}
            onChange={(e) => setSelectedStore(e.target.value ? Number(e.target.value) : null)}
            className="input-field w-64"
          >
            <option value="">Tat ca cua hang</option>
            {stores.map((s) => (
              <option key={s.storeId} value={s.storeId}>{s.name}</option>
            ))}
          </select>
        </div>
      </div>

      {/* Add Form */}
      {showAddForm && (
        <div className="card mb-6">
          <h3 className="font-semibold text-gray-700 mb-4">➕ Nhập kho mới</h3>
          <form onSubmit={handleAddInventory} className="grid grid-cols-1 md:grid-cols-4 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Product ID *</label>
              <input
                type="number"
                value={addForm.productId || ''}
                onChange={(e) => setAddForm({ ...addForm, productId: Number(e.target.value) })}
                className="input-field"
                placeholder="ID sản phẩm"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Cửa hàng *</label>
              <select
                value={addForm.storeId}
                onChange={(e) => setAddForm({ ...addForm, storeId: Number(e.target.value) })}
                className="input-field"
              >
                {stores.map((s) => (
                  <option key={s.storeId} value={s.storeId}>{s.name}</option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Số lượng</label>
              <input
                type="number"
                value={addForm.quantity}
                onChange={(e) => setAddForm({ ...addForm, quantity: Number(e.target.value) })}
                className="input-field"
                min={0}
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Ngưỡng cảnh báo</label>
              <input
                type="number"
                value={addForm.lowStockThreshold}
                onChange={(e) => setAddForm({ ...addForm, lowStockThreshold: Number(e.target.value) })}
                className="input-field"
                min={0}
              />
            </div>
            <div className="md:col-span-4 flex gap-3">
              <button type="submit" className="btn-primary">Nhập kho</button>
              <button type="button" onClick={() => setShowAddForm(false)} className="btn-secondary">Hủy</button>
            </div>
          </form>
        </div>
      )}

      {/* Inventory Table */}
      <div className="card overflow-x-auto">
        {loading ? (
          <div className="text-center py-10">
            <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full mx-auto"></div>
          </div>
        ) : inventory.length === 0 ? (
          <p className="text-center py-10 text-gray-500">Chưa có dữ liệu tồn kho</p>
        ) : (
          <table className="w-full">
            <thead>
              <tr className="border-b border-gray-200">
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">ID</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Sản phẩm</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Cửa hàng</th>
                <th className="text-right py-3 px-4 text-sm font-semibold text-gray-600">Tồn kho</th>
                <th className="text-right py-3 px-4 text-sm font-semibold text-gray-600">Ngưỡng</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Trạng thái</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {inventory.map((item) => {
                const isLow = item.quantity <= item.lowStockThreshold;
                return (
                  <tr key={item.inventoryId} className={`border-b border-gray-100 ${isLow ? 'bg-red-50' : 'hover:bg-gray-50'}`}>
                    <td className="py-3 px-4 text-sm text-gray-500">{item.inventoryId}</td>
                    <td className="py-3 px-4 text-sm font-medium text-gray-800">
                      {item.productName || `Product #${item.productId}`}
                    </td>
                    <td className="py-3 px-4 text-sm text-gray-600">
                      {item.storeName || `Store #${item.storeId}`}
                    </td>
                    <td className="py-3 px-4 text-right font-bold text-gray-800">
                      {formatNumber(item.quantity)}
                    </td>
                    <td className="py-3 px-4 text-right text-sm text-gray-500">
                      {formatNumber(item.lowStockThreshold)}
                    </td>
                    <td className="py-3 px-4 text-center">
                      {isLow ? (
                        <span className="inline-flex items-center gap-1 px-2 py-1 rounded-full text-xs font-medium bg-red-100 text-red-700">
                          <HiOutlineExclamation size={14} />
                          Sắp hết hàng
                        </span>
                      ) : (
                        <span className="px-2 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-700">
                          Dư hàng
                        </span>
                      )}
                    </td>
                    <td className="py-3 px-4 text-center">
                      <div className="flex items-center justify-center gap-1">
                        <button
                          onClick={() => {
                            const qty = prompt('Nhap so luong moi:', item.quantity.toString());
                            if (qty !== null && !isNaN(Number(qty))) {
                              handleUpdateQuantity(item, Number(qty));
                            }
                          }}
                          className="px-3 py-1 text-sm bg-blue-50 text-blue-600 rounded-lg hover:bg-blue-100"
                        >
                          Cập nhật
                        </button>
                      </div>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}
