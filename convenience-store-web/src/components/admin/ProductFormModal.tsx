import { useState, useEffect } from 'react';
import { HiOutlineX, HiOutlinePhotograph } from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import type { Product, Category } from '../../types';

interface Props {
  product: Product | null;
  categories: Category[];
  onClose: () => void;
  onSaved: () => void;
}

export default function ProductFormModal({ product, categories, onClose, onSaved }: Props) {
  const isEdit = !!product;

  const [form, setForm] = useState({
    sku: '',
    name: '',
    categoryId: 0,
    unitPrice: 0,
    costPrice: 0,
    unit: 'Cai',
    description: '',
    imageUrl: '',
    isActive: 'Y',
  });

  const [imageFile, setImageFile] = useState<File | null>(null);
  const [imagePreview, setImagePreview] = useState<string>('');
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (product) {
      setForm({
        sku: product.sku,
        name: product.name,
        categoryId: product.categoryId,
        unitPrice: product.unitPrice,
        costPrice: product.costPrice,
        unit: product.unit,
        description: product.description || '',
        imageUrl: product.imageUrl || '',
        isActive: product.isActive,
      });
      setImagePreview(product.imageUrl || '');
    }
  }, [product]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setForm((prev) => ({
      ...prev,
      [name]: name === 'unitPrice' || name === 'costPrice' || name === 'categoryId'
        ? Number(value)
        : value,
    }));
  };

  const handleImageChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      setImageFile(file);
      const reader = new FileReader();
      reader.onload = () => {
        setImagePreview(reader.result as string);
    };
      reader.readAsDataURL(file);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!form.name || !form.sku || !form.categoryId) {
      toast.error('Vui long dien day du thong tin bat buoc!');
      return;
    }

    setSaving(true);
    try {
      let imageUrl = form.imageUrl;

      // Upload image if selected
      if (imageFile) {
        const formData = new FormData();
        formData.append('file', imageFile);
        try {
          const uploadRes = await axiosClient.post('/Upload/image', formData, {
            headers: { 'Content-Type': 'multipart/form-data' },
          });
          const resData = uploadRes.data;
          imageUrl = resData?.data?.url || resData?.url || imageUrl;
        } catch (uploadErr: any) {
          console.warn('Upload failed:', uploadErr.response?.data || uploadErr);
          // Neu upload loi, giu URL cu hoac de trong
          toast.error('Upload anh that bai, thu nhap URL truc tiep');
          setSaving(false);
          return;
        }
      }

      const payload = { ...form, imageUrl };

      if (isEdit) {
        await axiosClient.put(`/Products/${product!.productId}`, payload);
        toast.success('Da cap nhat san pham!');
      } else {
        await axiosClient.post('/Products', payload);
        toast.success('Da them san pham moi!');
      }

      onSaved();
    } catch (err: any) {
      const errData = err.response?.data;
      let msg = 'Khong the luu san pham!';
      if (errData?.message) msg = errData.message;
      else if (errData?.errors) {
        const firstErr = Object.values(errData.errors).flat()[0];
        msg = firstErr as string;
      }
      toast.error(msg);
    } finally {
      setSaving(false);
    }
  };

  const units = ['Cai', 'Lon', 'Chai', 'Hop', 'Goi', 'Loc', 'Thoi', 'Thanh', 'Cay', 'Tuyp', 'Vi', 'Nai', 'Trai', 'Kg'];

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-2xl w-full max-w-2xl max-h-[90vh] overflow-y-auto">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b">
          <h2 className="text-xl font-bold text-gray-800">
            {isEdit ? '✏️ Sua san pham' : '➕ Them san pham moi'}
          </h2>
          <button onClick={onClose} className="p-2 hover:bg-gray-100 rounded-lg">
            <HiOutlineX size={24} />
          </button>
        </div>

        {/* Form */}
        <form onSubmit={handleSubmit} className="p-6 space-y-5">
          {/* Image Upload */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">Anh san pham</label>
            <div className="flex items-start gap-4">
              {imagePreview ? (
                <img
                  src={imagePreview}
                  alt="Preview"
                  className="w-24 h-24 object-cover rounded-lg border"
                />
              ) : (
                <div className="w-24 h-24 bg-gray-100 rounded-lg flex items-center justify-center border-2 border-dashed border-gray-300">
                  <HiOutlinePhotograph size={32} className="text-gray-400" />
                </div>
              )}
              <div className="flex-1">
                <input
                  type="file"
                  accept="image/*"
                  onChange={handleImageChange}
                  className="block w-full text-sm text-gray-500 file:mr-4 file:py-2 file:px-4 file:rounded-lg file:border-0 file:text-sm file:font-medium file:bg-blue-50 file:text-blue-700 hover:file:bg-blue-100"
                />
                <p className="text-xs text-gray-400 mt-1">Hoac nhap URL anh:</p>
                <input
                  type="text"
                  name="imageUrl"
                  value={form.imageUrl}
                  onChange={(e) => {
                    handleChange(e);
                    if (!imageFile) setImagePreview(e.target.value);
                  }}
                  placeholder="https://example.com/image.jpg"
                  className="input-field mt-1 text-sm"
                />
              </div>
            </div>
          </div>

          {/* Name + SKU */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Ten san pham <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                name="name"
                value={form.name}
                onChange={handleChange}
                placeholder="VD: Coca Cola lon 330ml"
                className="input-field"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Ma SKU <span className="text-red-500">*</span>
              </label>
              <input
                type="text"
                name="sku"
                value={form.sku}
                onChange={handleChange}
                placeholder="VD: CC-LON-330"
                className="input-field"
                required
              />
            </div>
          </div>

          {/* Category + Unit */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Danh muc <span className="text-red-500">*</span>
              </label>
              <select
                name="categoryId"
                value={form.categoryId}
                onChange={handleChange}
                className="input-field"
                required
              >
                <option value={0}>-- Chon danh muc --</option>
                {categories.map((cat) => (
                  <option key={cat.categoryId} value={cat.categoryId}>
                    {cat.name}
                  </option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Don vi tinh</label>
              <select
                name="unit"
                value={form.unit}
                onChange={handleChange}
                className="input-field"
              >
                {units.map((u) => (
                  <option key={u} value={u}>{u}</option>
                ))}
              </select>
            </div>
          </div>

          {/* Prices */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Gia ban (VND) <span className="text-red-500">*</span>
              </label>
              <input
                type="number"
                name="unitPrice"
                value={form.unitPrice}
                onChange={handleChange}
                placeholder="12000"
                className="input-field"
                min={0}
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Gia nhap (VND)</label>
              <input
                type="number"
                name="costPrice"
                value={form.costPrice}
                onChange={handleChange}
                placeholder="8500"
                className="input-field"
                min={0}
              />
            </div>
          </div>

          {/* Description */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Mo ta</label>
            <textarea
              name="description"
              value={form.description}
              onChange={handleChange}
              placeholder="Mo ta chi tiet san pham..."
              className="input-field h-24 resize-none"
            />
          </div>

          {/* Status (only for edit) */}
          {isEdit && (
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Trang thai</label>
              <select
                name="isActive"
                value={form.isActive}
                onChange={handleChange}
                className="input-field w-48"
              >
                <option value="Y">Hoat dong</option>
                <option value="N">Ngung ban</option>
              </select>
            </div>
          )}

          {/* Buttons */}
          <div className="flex justify-end gap-3 pt-4 border-t">
            <button type="button" onClick={onClose} className="btn-secondary">
              Huy
            </button>
            <button type="submit" disabled={saving} className="btn-primary disabled:opacity-50">
              {saving ? 'Dang luu...' : isEdit ? 'Cap nhat' : 'Them san pham'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
