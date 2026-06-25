import { useState, useEffect } from 'react';
import { useSearchParams, Link } from 'react-router-dom';
import { HiOutlineSearch, HiOutlineHeart, HiHeart } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import type { Product, Category } from '../../types';
import { formatCurrency } from '../../utils/format';
import useCartStore from '../../stores/cartStore';
import useAuthStore from '../../stores/authStore';
import toast from 'react-hot-toast';

export default function ProductsPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const [products, setProducts] = useState<Product[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState(searchParams.get('search') || '');
  const [selectedCategory, setSelectedCategory] = useState<number | null>(
    searchParams.get('category') ? Number(searchParams.get('category')) : null
  );
  const addItem = useCartStore((state) => state.addItem);
  const user = useAuthStore((state) => state.user);
  const [wishlist, setWishlist] = useState<Set<number>>(new Set());

  const fetchWishlist = async () => {
    if (!user?.userId || user.role !== 'CUSTOMER') return;
    try {
      const res = await axiosClient.get(`/Wishlist/${user.userId}`);
      const items = res.data?.data || [];
      setWishlist(new Set(items.map((w: any) => w.productId)));
    } catch { /* ignore */ }
  };

  const toggleWishlist = async (e: React.MouseEvent, productId: number) => {
    e.preventDefault();
    e.stopPropagation();
    if (!user?.userId || user.role !== 'CUSTOMER') {
      toast.error('Vui lòng đăng nhập để sử dụng!');
      return;
    }
    try {
      if (wishlist.has(productId)) {
        await axiosClient.delete(`/Wishlist/${user.userId}/remove/${productId}`);
        setWishlist(prev => { const n = new Set(prev); n.delete(productId); return n; });
        toast.success('Đã xóa khỏi yêu thích');
      } else {
        await axiosClient.post(`/Wishlist/${user.userId}/add/${productId}`);
        setWishlist(prev => new Set(prev).add(productId));
        toast.success('Đã thêm vào yêu thích ❤️');
      }
    } catch { toast.error('Có lỗi xảy ra'); }
  };

  const fetchProducts = async () => {
    setLoading(true);
    try {
      const params: any = { storeId: 1 };
      if (search) params.search = search;
      if (selectedCategory) params.categoryId = selectedCategory;

      const res = await axiosClient.get('/Products', { params });
      const data = res.data;
      const prods = Array.isArray(data) ? data : data?.data?.items || data?.data || data?.items || [];
      setProducts(prods.filter((p: Product) => p.isActive === 'Y'));
    } catch (err) {
      console.error('Fetch products error:', err);
    } finally {
      setLoading(false);
    }
  };

  const fetchCategories = async () => {
    try {
      const res = await axiosClient.get('/Categories');
      const data = res.data;
      setCategories(Array.isArray(data) ? data : data?.data || []);
    } catch { /* ignore */ }
  };

  useEffect(() => {
    fetchCategories();
    fetchWishlist();
  }, [user?.userId]);

  useEffect(() => {
    fetchProducts();
  }, [selectedCategory]);

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    fetchProducts();
  };

  const handleAddToCart = (product: Product) => {
    addItem({
      productId: product.productId,
      name: product.name,
      unitPrice: product.unitPrice,
      imageUrl: product.imageUrl || '',
    });
    toast.success(`Đã thêm "${product.name}" vào giỏ!`);
  };

  return (
    <div className="max-w-7xl mx-auto px-4 py-6">
      <h1 className="text-2xl font-bold text-gray-800 mb-6">📦 Tất cả sản phẩm</h1>

      {/* Search + Filter */}
      <div className="flex flex-col md:flex-row gap-4 mb-6">
        <form onSubmit={handleSearch} className="flex-1 flex gap-2">
          <div className="relative flex-1">
            <HiOutlineSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={20} />
            <input
              type="text"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Tìm kiếm sản phẩm..."
              className="w-full pl-10 pr-4 py-2.5 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>
          <button type="submit" className="bg-blue-600 text-white px-5 py-2.5 rounded-lg hover:bg-blue-700">
            Tìm kiếm
          </button>
        </form>

        <select
          value={selectedCategory || ''}
          onChange={(e) => setSelectedCategory(e.target.value ? Number(e.target.value) : null)}
          className="px-4 py-2.5 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 w-full md:w-56"
        >
          <option value="">Tất cả danh mục</option>
          {categories.filter((c) => !c.parentId).map((cat) => (
            <option key={cat.categoryId} value={cat.categoryId}>{cat.name}</option>
          ))}
        </select>
      </div>

      {/* Products Grid */}
      {loading ? (
        <div className="flex items-center justify-center h-48">
          <div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div>
        </div>
      ) : products.length === 0 ? (
        <div className="text-center py-16 bg-white rounded-xl">
          <div className="text-5xl mb-3">🔍</div>
          <p className="text-gray-500 text-lg">Không tìm thấy sản phẩm nào</p>
          <p className="text-gray-400 text-sm mt-1">Thử thay đổi từ khóa hoặc danh mục</p>
        </div>
      ) : (
        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 gap-4">
          {products.map((product) => (
            <div key={product.productId} className={`bg-white rounded-xl shadow-sm overflow-hidden hover:shadow-md transition-shadow group ${product.isOnSale ? 'ring-2 ring-red-400 ring-opacity-60' : ''}`}>
              <Link to={`/products/${product.productId}`} className="block">
                <div className="aspect-square bg-gray-100 relative overflow-hidden">
                  {product.imageUrl ? (
                    <img
                      src={product.imageUrl}
                      alt={product.name}
                      className="w-full h-full object-cover group-hover:scale-105 transition-transform"
                      onError={(e) => { (e.target as HTMLImageElement).style.display = 'none'; }}
                    />
                  ) : (
                    <div className="w-full h-full flex items-center justify-center text-gray-300 text-4xl">📦</div>
                  )}
                  {product.isOnSale && product.discountPct ? (
                    <span className="absolute top-2 left-2 bg-red-500 text-white text-xs px-2 py-1 rounded-full font-bold shadow-lg">
                      🏷️ -{product.discountPct}%
                    </span>
                  ) : null}
                  <button
                    onClick={(e) => toggleWishlist(e, product.productId)}
                    className="absolute top-2 right-2 p-1.5 bg-white/80 rounded-full shadow hover:bg-white transition-all"
                  >
                    {wishlist.has(product.productId) ? (
                      <HiHeart size={20} className="text-red-500" />
                    ) : (
                      <HiOutlineHeart size={20} className="text-gray-400 hover:text-red-400" />
                    )}
                  </button>
                </div>
              </Link>
              <div className="p-3">
                <Link to={`/products/${product.productId}`}>
                  <h3 className="text-sm font-medium text-gray-800 line-clamp-2 mb-1 hover:text-blue-600 transition-colors">{product.name}</h3>
                </Link>
                <p className="text-xs text-gray-400 mb-1">{product.unit}</p>
                {product.isOnSale && product.salePrice ? (
                  <div className="mb-2">
                    <span className="text-xs text-gray-400 line-through">{formatCurrency(product.unitPrice)}</span>
                    <p className="text-lg font-bold text-red-500">{formatCurrency(product.salePrice)}</p>
                  </div>
                ) : (
                  <p className="text-lg font-bold text-blue-600 mb-2">{formatCurrency(product.unitPrice)}</p>
                )}
                <button
                  onClick={() => handleAddToCart(product)}
                  className="w-full bg-blue-600 text-white text-sm py-2 rounded-lg hover:bg-blue-700 transition-colors"
                >
                  + Thêm vào giỏ
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
