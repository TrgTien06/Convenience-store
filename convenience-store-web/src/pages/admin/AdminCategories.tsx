import { useState, useEffect } from 'react';
import { HiOutlinePlus, HiOutlinePencil, HiOutlineTrash } from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import type { Category } from '../../types';

export default function AdminCategories() {
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingCat, setEditingCat] = useState<Category | null>(null);
  const [form, setForm] = useState({
    name: '',
    parentId: null as number | null,
    isPerishable: 'N',
    allowReturn: 'Y',
  });

  const fetchCategories = async () => {
    setLoading(true);
    try {
      const res = await axiosClient.get('/Categories', {
        params: { pageSize: 1000 }
      });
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
      setCategories(items);
    } catch {
      toast.error('Không thể tải danh mục!');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchCategories();
  }, []);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.name) {
      toast.error('Vui lòng nhập tên danh mục!');
      return;
    }

    try {
      // Convert Y/N sang true/false cho backend
      const payload = {
        name: form.name,
        parentId: form.parentId,
        isPerishable: form.isPerishable === 'Y',
        allowReturn: form.allowReturn === 'Y',
      };

      if (editingCat) {
        await axiosClient.put(`/Categories/${editingCat.categoryId}`, payload);
        toast.success('Đã cập nhật danh mục!');
      } else {
        await axiosClient.post('/Categories', payload);
        toast.success('Đã thêm danh mục mới!');
      }
      setShowForm(false);
      setEditingCat(null);
      setForm({ name: '', parentId: null, isPerishable: 'N', allowReturn: 'Y' });
      fetchCategories();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi lưu danh mục');
    }
  };

  const handleEdit = (cat: Category) => {
    setEditingCat(cat);
    setForm({
      name: cat.name,
      parentId: cat.parentId,
      isPerishable: cat.isPerishable,
      allowReturn: cat.allowReturn,
    });
    setShowForm(true);
  };

  const handleDelete = async (cat: Category) => {
    if (!confirm(`Xoa danh muc "${cat.name}"?`)) return;
    try {
      await axiosClient.delete(`/Categories/${cat.categoryId}`);
      toast.success('Da xoa danh muc!');
      fetchCategories();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Không thể xóa (có thể có sản phẩm liên quan)');
    }
  };

  const parentCategories = categories.filter((c) => !c.parentId);

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">📂 Quan ly danh muc</h1>
        <button
          onClick={() => {
            setEditingCat(null);
            setForm({ name: '', parentId: null, isPerishable: 'N', allowReturn: 'Y' });
            setShowForm(!showForm);
          }}
          className="btn-primary flex items-center gap-2"
        >
          <HiOutlinePlus size={20} />
          Thêm danh mục
        </button>
      </div>

      {/* Form */}
      {showForm && (
        <div className="card mb-6">
          <h3 className="font-semibold text-gray-700 mb-4">
            {editingCat ? '✏️ Sửa danh mục' : '➕ Thêm danh mục mới'}
          </h3>
          <form onSubmit={handleSubmit} className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Tên danh mục *</label>
              <input
                type="text"
                value={form.name}
                onChange={(e) => setForm({ ...form, name: e.target.value })}
                className="input-field"
                placeholder="VD: Nuoc ngot"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Danh mục cha</label>
              <select
                value={form.parentId || ''}
                onChange={(e) => setForm({ ...form, parentId: e.target.value ? Number(e.target.value) : null })}
                className="input-field"
              >
                <option value="">-- Không có (danh mục gốc) --</option>
                {parentCategories.map((cat) => (
                  <option key={cat.categoryId} value={cat.categoryId}>{cat.name}</option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Hàng dễ hư hỏng?</label>
              <select
                value={form.isPerishable}
                onChange={(e) => setForm({ ...form, isPerishable: e.target.value })}
                className="input-field"
              >
                <option value="N">Không</option>
                <option value="Y">Có</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Cho phep tra hang?</label>
              <select
                value={form.allowReturn}
                onChange={(e) => setForm({ ...form, allowReturn: e.target.value })}
                className="input-field"
              >
                <option value="Y">Có</option>
                <option value="N">Không</option>
              </select>
            </div>
            <div className="md:col-span-2 flex gap-3">
              <button type="submit" className="btn-primary">
                {editingCat ? 'Cap nhat' : 'Them'}
              </button>
              <button
                type="button"
                onClick={() => { setShowForm(false); setEditingCat(null); }}
                className="btn-secondary"
              >
                Hủy
              </button>
            </div>
          </form>
        </div>
      )}

      {/* Table */}
      <div className="card overflow-x-auto">
        {loading ? (
          <div className="text-center py-10">
            <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full mx-auto mb-3"></div>
          </div>
        ) : categories.length === 0 ? (
          <p className="text-center py-10 text-gray-500">Chưa có danh mục nào</p>
        ) : (
          <table className="w-full">
            <thead>
              <tr className="border-b border-gray-200">
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">ID</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Tên danh mục</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Danh mục cha</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Dễ hư hỏng</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Cho trả hàng</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {categories.map((cat) => (
                <tr key={cat.categoryId} className="border-b border-gray-100 hover:bg-gray-50">
                  <td className="py-3 px-4 text-sm text-gray-500">{cat.categoryId}</td>
                  <td className="py-3 px-4 font-medium text-gray-800">
                    {cat.parentId ? '└─ ' : ''}{cat.name}
                  </td>
                  <td className="py-3 px-4 text-sm text-gray-600">
                    {cat.parentId
                      ? categories.find((c) => c.categoryId === cat.parentId)?.name || '-'
                      : '-'}
                  </td>
                  <td className="py-3 px-4 text-center">
                    <span className={`px-2 py-1 rounded-full text-xs ${cat.isPerishable === 'Y' ? 'bg-orange-100 text-orange-700' : 'bg-gray-100 text-gray-600'}`}>
                      {cat.isPerishable === 'Y' ? 'Có' : 'Không'}
                    </span>
                  </td>
                  <td className="py-3 px-4 text-center">
                    <span className={`px-2 py-1 rounded-full text-xs ${cat.allowReturn === 'Y' ? 'bg-blue-100 text-blue-700' : 'bg-red-100 text-red-700'}`}>
                      {cat.allowReturn === 'Y' ? 'Có' : 'Không'}
                    </span>
                  </td>
                  <td className="py-3 px-4">
                    <div className="flex items-center justify-center gap-2">
                      <button onClick={() => handleEdit(cat)} className="p-2 text-blue-600 hover:bg-blue-50 rounded-lg">
                        <HiOutlinePencil size={18} />
                      </button>
                      <button onClick={() => handleDelete(cat)} className="p-2 text-red-600 hover:bg-red-50 rounded-lg">
                        <HiOutlineTrash size={18} />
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
