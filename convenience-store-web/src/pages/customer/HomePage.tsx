import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import axiosClient from '../../api/axiosClient';
import type { Product, Category } from '../../types';
import { formatCurrency } from '../../utils/format';
import useCartStore from '../../stores/cartStore';
import toast from 'react-hot-toast';
import useAuthStore from '../../stores/authStore';

export default function HomePage() {
  const [products, setProducts] = useState<Product[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);
  const addItem = useCartStore((state) => state.addItem);
  const { isAuthenticated } = useAuthStore();
  const navigate = useNavigate();

  useEffect(() => {
    const fetchData = async () => {
      setLoading(true);

      // Fetch products with storeId=1 to include flash sale/discount info
      try {
        const prodRes = await axiosClient.get('/Products', { params: { storeId: 1, pageSize: 50 } });
        const prodData = prodRes.data;
        let prods: Product[] = [];

        if (prodData?.data?.items) {
          prods = prodData.data.items;
        } else if (Array.isArray(prodData?.data)) {
          prods = prodData.data;
        } else if (Array.isArray(prodData)) {
          prods = prodData;
        } else if (prodData?.items) {
          prods = prodData.items;
        }

        setProducts(prods);
      } catch (err) {
        console.error('Fetch products error:', err);
      }

      // Fetch categories
      try {
        const catRes = await axiosClient.get('/Categories');
        const catData = catRes.data;
        let cats: Category[] = [];

        if (Array.isArray(catData?.data)) {
          cats = catData.data;
        } else if (Array.isArray(catData)) {
          cats = catData;
        } else if (catData?.data?.items) {
          cats = catData.data.items;
        }

        setCategories(cats);
      } catch (err) {
        console.error('Fetch categories error:', err);
      }

      setLoading(false);
    };

    fetchData();
  }, []);

  // Sort: products with promotions first, then the rest
  const sortedProducts = [...products].sort((a, b) => {
    const aOnSale = a.isOnSale ? 1 : 0;
    const bOnSale = b.isOnSale ? 1 : 0;
    if (aOnSale !== bOnSale) return bOnSale - aOnSale; // on-sale first
    // Within on-sale, higher discount first
    if (a.isOnSale && b.isOnSale) {
      return (b.discountPct || 0) - (a.discountPct || 0);
    }
    return 0;
  });

  const handleAddToCart = (product: Product) => {
    if (!isAuthenticated) {
      toast.error('Vui lòng đăng nhập trước khi mua hàng!');
      navigate('/customer-login');
      return;
    }
    addItem({
      productId: product.productId,
      name: product.name,
      unitPrice: product.isOnSale && product.salePrice ? product.salePrice : product.unitPrice,
      imageUrl: product.imageUrl || '',
    });
    toast.success(`Đã thêm "${product.name}" vào giỏ hàng!`);
  };

  if (loading) {
    return (
      <div className="max-w-7xl mx-auto px-4 py-8">
        {/* Skeleton Hero */}
        <div className="h-48 bg-gray-200 rounded-2xl mb-8 animate-pulse" />

        {/* Skeleton Categories */}
        <div className="flex gap-3 mb-8">
          {[...Array(5)].map((_, i) => (
            <div key={i} className="h-10 w-24 bg-gray-200 rounded-full animate-pulse" />
          ))}
        </div>

        {/* Skeleton Products */}
        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 gap-4">
          {[...Array(10)].map((_, i) => (
            <div key={i} className="bg-white rounded-xl overflow-hidden shadow-sm">
              <div className="aspect-square bg-gray-200 animate-pulse" />
              <div className="p-3 space-y-2">
                <div className="h-4 bg-gray-200 rounded animate-pulse" />
                <div className="h-4 bg-gray-200 rounded w-2/3 animate-pulse" />
                <div className="h-8 bg-gray-200 rounded animate-pulse" />
              </div>
            </div>
          ))}
        </div>
      </div>
    );
  }

  return (
    <div>
      {/* ===== HERO BANNER ===== */}
      <div className="bg-gradient-to-r from-blue-600 via-blue-700 to-blue-800 text-white relative overflow-hidden">
        {/* Decorative circles */}
        <div className="absolute -top-20 -right-20 w-80 h-80 bg-white/5 rounded-full" />
        <div className="absolute -bottom-16 -left-16 w-64 h-64 bg-white/5 rounded-full" />

        <div className="max-w-7xl mx-auto px-4 py-12 md:py-20 relative z-10">
          <h1 className="text-3xl md:text-5xl font-bold mb-4">
            🏪 Chào mừng đến <span className="text-yellow-300">HTT</span>
          </h1>
          <p className="text-lg md:text-xl text-blue-200 mb-8">
            Cửa hàng tiện lợi 24/7 - Mua sắm nhanh chóng, tiện lợi
          </p>

          {/* Stats */}
          <div className="flex flex-wrap gap-4 mb-8">
            {[
              { num: `${products.length}+`, label: 'Sản phẩm' },
              { num: `${categories.length}`, label: 'Danh mục' },
              { num: '24/7', label: 'Phục vụ' },
            ].map((stat, i) => (
              <div
                key={i}
                className="bg-white/10 backdrop-blur-sm px-6 py-3 rounded-xl flex flex-col items-center"
              >
                <span className="text-2xl font-bold">{stat.num}</span>
                <span className="text-xs text-blue-200 mt-1">{stat.label}</span>
              </div>
            ))}
          </div>

          <Link
            to="/products"
            className="inline-block bg-white text-blue-700 px-6 py-3 rounded-lg font-semibold hover:bg-blue-50 transition-colors shadow-lg"
          >
            Xem tất cả sản phẩm →
          </Link>
        </div>
      </div>

      <div className="max-w-7xl mx-auto px-4 py-8">
        {/* ===== DANH MỤC ===== */}
        {categories.length > 0 && (
          <div className="mb-10">
            <h2 className="text-2xl font-bold text-gray-800 mb-4">📂 Danh mục</h2>
            <div className="flex flex-wrap gap-3">
              {categories
                .filter((c) => !c.parentId)
                .map((cat) => (
                  <Link
                    key={cat.categoryId}
                    to={`/products?category=${cat.categoryId}`}
                    className="px-4 py-2 bg-white rounded-full shadow-sm border hover:border-blue-500 hover:text-blue-600 transition-all hover:shadow-md text-sm font-medium text-gray-700 flex items-center gap-2"
                  >
                    {cat.name}
                    <span className="bg-gray-100 text-gray-500 text-xs px-2 py-0.5 rounded-full">
                      {cat.productCount}
                    </span>
                  </Link>
                ))}
            </div>
          </div>
        )}

        {/* ===== SẢN PHẨM NỔI BẬT ===== */}
        <div className="mb-10">
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-2xl font-bold text-gray-800">🔥 Sản phẩm nổi bật</h2>
            <Link
              to="/products"
              className="text-blue-600 hover:text-blue-700 text-sm font-medium"
            >
              Xem tất cả →
            </Link>
          </div>

          {products.length === 0 ? (
            <div className="text-center py-12 bg-white rounded-xl">
              <div className="text-5xl mb-3">📭</div>
              <p className="text-gray-500">Chưa có sản phẩm nào. Vui lòng quay lại sau!</p>
            </div>
          ) : (
            <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 gap-4">
              {sortedProducts.slice(0, 10).map((product) => (
                <div
                  key={product.productId}
                  className={`bg-white rounded-xl shadow-sm overflow-hidden hover:shadow-lg transition-all duration-300 group hover:-translate-y-1 ${product.isOnSale ? 'ring-2 ring-red-400 ring-opacity-60' : ''}`}
                >
                  {/* Image */}
                  <div className="aspect-square bg-gray-100 relative overflow-hidden">
                    {product.imageUrl ? (
                      <img
                        src={product.imageUrl}
                        alt={product.name}
                        className="w-full h-full object-cover group-hover:scale-105 transition-transform duration-300"
                        onError={(e) => {
                          (e.target as HTMLImageElement).style.display = 'none';
                        }}
                      />
                    ) : (
                      <div className="w-full h-full flex flex-col items-center justify-center text-gray-300 gap-1">
                        <span className="text-4xl">📦</span>
                        <span className="text-xs">Chưa có ảnh</span>
                      </div>
                    )}

                    {/* Discount badge */}
                    {product.isOnSale && product.discountPct ? (
                      <span className="absolute top-2 left-2 bg-red-500 text-white text-xs px-2 py-1 rounded-full font-bold animate-pulse shadow-lg">
                        🏷️ -{product.discountPct}%
                      </span>
                    ) : product.categoryName ? (
                      <span className="absolute top-2 left-2 bg-blue-600 text-white text-xs px-2 py-1 rounded-full font-medium">
                        {product.categoryName}
                      </span>
                    ) : null}
                  </div>

                  {/* Info */}
                  <div className="p-3">
                    <Link to={`/products/${product.productId}`}>
                      <h3 className="text-sm font-medium text-gray-800 line-clamp-2 mb-2 hover:text-blue-600 transition-colors min-h-[2.5rem]">
                        {product.name}
                      </h3>
                    </Link>

                    <div className="mb-3">
                      {product.isOnSale && product.salePrice ? (
                        <div className="flex flex-col">
                          <span className="text-xs text-gray-400 line-through">
                            {formatCurrency(product.unitPrice)}
                          </span>
                          <div className="flex items-center gap-1">
                            <p className="text-lg font-bold text-red-500">
                              {formatCurrency(product.salePrice)}
                            </p>
                            {product.unit && (
                              <span className="text-xs text-gray-400">/{product.unit}</span>
                            )}
                          </div>
                        </div>
                      ) : (
                        <div className="flex items-center justify-between">
                          <p className="text-lg font-bold text-red-500">
                            {formatCurrency(product.unitPrice)}
                          </p>
                          {product.unit && (
                            <span className="text-xs text-gray-400">/{product.unit}</span>
                          )}
                        </div>
                      )}
                    </div>

                    <button
                      onClick={() => handleAddToCart(product)}
                      className="w-full bg-blue-600 text-white text-sm py-2.5 rounded-lg hover:bg-blue-700 transition-colors font-medium flex items-center justify-center gap-1"
                    >
                      🛒 Thêm vào giỏ
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* ===== TÍNH NĂNG ===== */}
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-10">
          {[
            { icon: '🚚', title: 'Giao hàng nhanh', desc: 'Trong vòng 30 phút' },
            { icon: '💰', title: 'Giá tốt nhất', desc: 'Cam kết giá cạnh tranh' },
            { icon: '🔄', title: 'Đổi trả dễ dàng', desc: 'Trong vòng 24 giờ' },
            { icon: '🛡️', title: 'Chất lượng đảm bảo', desc: 'Sản phẩm chính hãng' },
          ].map((feature, i) => (
            <div
              key={i}
              className="bg-white rounded-xl p-4 text-center shadow-sm hover:shadow-md transition-shadow"
            >
              <div className="text-3xl mb-2">{feature.icon}</div>
              <h3 className="font-semibold text-gray-800 text-sm mb-1">{feature.title}</h3>
              <p className="text-xs text-gray-500">{feature.desc}</p>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
