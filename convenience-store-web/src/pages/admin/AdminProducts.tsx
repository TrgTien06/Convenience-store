import { useState, useEffect } from 'react';
import { HiOutlinePlus, HiOutlinePencil, HiOutlineTrash, HiOutlineSearch } from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import type { Product, Category } from '../../types';
import ProductFormModal from '../../components/admin/ProductFormModal';
import { formatCurrency } from '../../utils/format';

export default function AdminProducts() {
  const [products, setProducts] = useState<Product[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [selectedCategory, setSelectedCategory] = useState<number | null>(null);
  const [showModal, setShowModal] = useState(false);
  const [editingProduct, setEditingProduct] = useState<Product | null>(null);

  // Fetch products
  const fetchProducts = async () => {
    setLoading(true);
    try {
      const params: any = {};
      if (search) params.search = search;
      if (selectedCategory) params.categoryId = selectedCategory;

      const res = await axiosClient.get('/Products', { 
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
      setProducts(items);
    } catch (err: any) {
      console.error('Fetch products error:', err);
      toast.error('Không thể tải sản phẩm!');
    } finally {
      setLoading(false);
    }
  };

  // Fetch categories
  const fetchCategories = async () => {
    try {
      const res = await axiosClient.get('/Categories', {
        params: { pageSize: 1000 }
      });
      const data = res.data;
      if (Array.isArray(data)) {
        setCategories(data);
      } else if (data?.data && Array.isArray(data.data)) {
        setCategories(data.data);
      } else {
        setCategories([]);
      }
    } catch (err) {
      console.error('Fetch categories error:', err);
    }
  };

  useEffect(() => {
    fetchProducts();
    fetchCategories();
  }, []);

  useEffect(() => {
    fetchProducts();
  }, [selectedCategory]);

  // Search handler
  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    fetchProducts();
  };

  // Delete product
  const handleDelete = async (product: Product) => {
    if (!confirm(`Ban co chac muon xoa "${product.name}"?`)) return;

    try {
      await axiosClient.delete(`/Products/${product.productId}`);
      toast.success('Da xoa san pham!');
      fetchProducts();
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Không thể xóa sản phẩm!');
    }
  };

  // Open modal for create/edit
  const openCreate = () => {
    setEditingProduct(null);
    setShowModal(true);
  };

  const openEdit = (product: Product) => {
    setEditingProduct(product);
    setShowModal(true);
  };

  const handleSaved = () => {
    setShowModal(false);
    setEditingProduct(null);
    fetchProducts();
  };

  // Get category name
  const getCategoryName = (categoryId: number) => {
    const cat = categories.find((c) => c.categoryId === categoryId);
    return cat?.name || `ID: ${categoryId}`;
  };

  return (
    <div>
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">📦 Quản lý sản phẩm</h1>
        <button onClick={openCreate} className="btn-primary flex items-center gap-2">
          <HiOutlinePlus size={20} />
          Thêm sản phẩm
        </button>
      </div>

      {/* Filters */}
      <div className="card mb-6">
        <div className="flex flex-col md:flex-row gap-4">
          {/* Search */}
          <form onSubmit={handleSearch} className="flex-1 flex gap-2">
            <div className="relative flex-1">
              <HiOutlineSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={20} />
              <input
                type="text"
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Tim kiem san pham..."
                className="input-field pl-10"
              />
            </div>
            <button type="submit" className="btn-primary">
              Tim
            </button>
          </form>

          {/* Category filter */}
          <select
            value={selectedCategory || ''}
            onChange={(e) => setSelectedCategory(e.target.value ? Number(e.target.value) : null)}
            className="input-field w-full md:w-64"
          >
            <option value="">Tất cả danh mục</option>
            {categories.map((cat) => (
              <option key={cat.categoryId} value={cat.categoryId}>
                {cat.name}
              </option>
            ))}
          </select>
        </div>
      </div>

      {/* Products Table */}
      <div className="card overflow-x-auto">
        {loading ? (
          <div className="text-center py-10">
            <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full mx-auto mb-3"></div>
            <p className="text-gray-500">Đang tải...</p>
          </div>
        ) : products.length === 0 ? (
          <div className="text-center py-10">
            <div className="text-5xl mb-3">📭</div>
            <p className="text-gray-500 mb-4">Chưa có sản phẩm nào</p>
            <button onClick={openCreate} className="btn-primary">
              + Thêm sản phẩm đầu tiên
            </button>
          </div>
        ) : (
          <table className="w-full">
            <thead>
              <tr className="border-b border-gray-200">
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Ảnh</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Tên sản phẩm</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">SKU</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Danh mục</th>
                <th className="text-right py-3 px-4 text-sm font-semibold text-gray-600">Giá bán</th>
                <th className="text-right py-3 px-4 text-sm font-semibold text-gray-600">Giá nhập</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">ĐVT</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Trạng thái</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {products.map((product) => (
                <tr key={product.productId} className="border-b border-gray-100 hover:bg-gray-50">
                  <td className="py-3 px-4">
                    {product.imageUrl ? (
                      <img
                        src={product.imageUrl}
                        alt={product.name}
                        className="w-12 h-12 object-cover rounded-lg"
                        onError={(e) => {
                          (e.target as HTMLImageElement).src = 'https://via.placeholder.com/48?text=No+Img';
                        }}
                      />
                    ) : (
                      <div className="w-12 h-12 bg-gray-200 rounded-lg flex items-center justify-center text-gray-400 text-xs">
                        No img
                      </div>
                    )}
                  </td>
                  <td className="py-3 px-4">
                    <p className="font-medium text-gray-800">{product.name}</p>
                    <p className="text-xs text-gray-500 mt-1 line-clamp-1">{product.description}</p>
                  </td>
                  <td className="py-3 px-4 text-sm text-gray-600">{product.sku}</td>
                  <td className="py-3 px-4 text-sm text-gray-600">{getCategoryName(product.categoryId)}</td>
                  <td className="py-3 px-4 text-right font-medium text-blue-600">
                    {formatCurrency(product.unitPrice)}
                  </td>
                  <td className="py-3 px-4 text-right text-sm text-gray-500">
                    {formatCurrency(product.costPrice)}
                  </td>
                  <td className="py-3 px-4 text-center text-sm text-gray-600">{product.unit}</td>
                  <td className="py-3 px-4 text-center">
                    <span
                      className={`px-2 py-1 rounded-full text-xs font-medium ${product.isActive === 'Y'
                        ? 'bg-blue-100 text-blue-700'
                        : 'bg-red-100 text-red-700'
                        }`}
                    >
                      {product.isActive === 'Y' ? 'Hoạt động' : 'Ngừng hoạt động'}
                    </span>
                  </td>
                  <td className="py-3 px-4">
                    <div className="flex items-center justify-center gap-2">
                      <button
                        onClick={() => openEdit(product)}
                        className="p-2 text-blue-600 hover:bg-blue-50 rounded-lg transition-colors"
                        title="Sua"
                      >
                        <HiOutlinePencil size={18} />
                      </button>
                      <button
                        onClick={() => handleDelete(product)}
                        className="p-2 text-red-600 hover:bg-red-50 rounded-lg transition-colors"
                        title="Xoa"
                      >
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

      {/* Product Form Modal */}
      {showModal && (
        <ProductFormModal
          product={editingProduct}
          categories={categories}
          onClose={() => {
            setShowModal(false);
            setEditingProduct(null);
          }}
          onSaved={handleSaved}
        />
      )}
    </div>
  );
}
