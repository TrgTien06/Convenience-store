import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { HiOutlineHeart, HiHeart, HiOutlineShoppingCart, HiOutlineTrash } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import useAuthStore from '../../stores/authStore';
import useCartStore from '../../stores/cartStore';
import { formatCurrency } from '../../utils/format';
import toast from 'react-hot-toast';

interface WishlistItem {
  wishlistId: number;
  productId: number;
  productName: string;
  productImage?: string;
  unitPrice: number;
  unit?: string;
  isOnSale: boolean;
  salePrice?: number;
  discountPct?: number;
  createdAt: string;
}

export default function WishlistPage() {
  const [items, setItems] = useState<WishlistItem[]>([]);
  const [loading, setLoading] = useState(true);
  const user = useAuthStore((state) => state.user);
  const addItem = useCartStore((state) => state.addItem);

  const fetchWishlist = async () => {
    if (!user?.userId) return;
    setLoading(true);
    try {
      const res = await axiosClient.get(`/Wishlist/${user.userId}?storeId=1`);
      setItems(res.data?.data || []);
    } catch { /* ignore */ }
    setLoading(false);
  };

  useEffect(() => { fetchWishlist(); }, [user?.userId]);

  const handleRemove = async (productId: number) => {
    if (!user?.userId) return;
    try {
      await axiosClient.delete(`/Wishlist/${user.userId}/remove/${productId}`);
      setItems(prev => prev.filter(i => i.productId !== productId));
      toast.success('Đã xóa khỏi yêu thích');
    } catch { toast.error('Có lỗi xảy ra'); }
  };

  const handleAddToCart = (item: WishlistItem) => {
    addItem({
      productId: item.productId,
      name: item.productName,
      unitPrice: item.isOnSale && item.salePrice ? item.salePrice : item.unitPrice,
      imageUrl: item.productImage || '',
    });
    toast.success(`Đã thêm "${item.productName}" vào giỏ!`);
  };

  if (!user?.userId) {
    return (
      <div className="max-w-4xl mx-auto px-4 py-16 text-center">
        <div className="text-6xl mb-4">🔒</div>
        <h2 className="text-2xl font-bold text-gray-800 mb-2">Vui lòng đăng nhập</h2>
        <p className="text-gray-500 mb-6">Đăng nhập để xem danh sách yêu thích của bạn</p>
        <Link to="/customer-login" className="bg-blue-600 text-white px-6 py-3 rounded-lg font-medium hover:bg-blue-700">
          Đăng nhập
        </Link>
      </div>
    );
  }

  return (
    <div className="max-w-5xl mx-auto px-4 py-6">
      <div className="flex items-center gap-3 mb-6">
        <HiHeart size={28} className="text-red-500" />
        <h1 className="text-2xl font-bold text-gray-800">Sản phẩm yêu thích</h1>
        <span className="bg-red-100 text-red-600 text-sm font-medium px-2.5 py-0.5 rounded-full">
          {items.length} sản phẩm
        </span>
      </div>

      {loading ? (
        <div className="flex items-center justify-center h-48">
          <div className="animate-spin h-10 w-10 border-4 border-red-400 border-t-transparent rounded-full"></div>
        </div>
      ) : items.length === 0 ? (
        <div className="text-center py-16 bg-white rounded-xl shadow-sm">
          <div className="text-6xl mb-4">💝</div>
          <h2 className="text-xl font-bold text-gray-800 mb-2">Chưa có sản phẩm yêu thích</h2>
          <p className="text-gray-500 mb-6">Nhấn vào ❤️ trên sản phẩm để thêm vào đây</p>
          <Link to="/products" className="bg-blue-600 text-white px-6 py-3 rounded-lg font-medium hover:bg-blue-700">
            Khám phá sản phẩm
          </Link>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {items.map((item) => (
            <div key={item.wishlistId} className="bg-white rounded-xl shadow-sm overflow-hidden flex hover:shadow-md transition-shadow">
              <Link to={`/products/${item.productId}`} className="w-32 h-32 bg-gray-100 flex-shrink-0 relative overflow-hidden">
                {item.productImage ? (
                  <img src={item.productImage} alt={item.productName} className="w-full h-full object-cover" 
                    onError={(e) => { (e.target as HTMLImageElement).style.display = 'none'; }} />
                ) : (
                  <div className="w-full h-full flex items-center justify-center text-3xl text-gray-300">📦</div>
                )}
                {item.isOnSale && item.discountPct && (
                  <span className="absolute top-1 left-1 bg-red-500 text-white text-xs px-1.5 py-0.5 rounded-full font-bold">
                    -{item.discountPct}%
                  </span>
                )}
              </Link>

              <div className="flex-1 p-4 flex flex-col justify-between">
                <div>
                  <Link to={`/products/${item.productId}`} className="font-medium text-gray-800 hover:text-blue-600 transition-colors line-clamp-1">
                    {item.productName}
                  </Link>
                  <p className="text-xs text-gray-400 mt-0.5">{item.unit}</p>
                  <div className="mt-1">
                    {item.isOnSale && item.salePrice ? (
                      <div className="flex items-center gap-2">
                        <span className="text-lg font-bold text-red-500">{formatCurrency(item.salePrice)}</span>
                        <span className="text-xs text-gray-400 line-through">{formatCurrency(item.unitPrice)}</span>
                      </div>
                    ) : (
                      <span className="text-lg font-bold text-blue-600">{formatCurrency(item.unitPrice)}</span>
                    )}
                  </div>
                </div>

                <div className="flex items-center gap-2 mt-2">
                  <button onClick={() => handleAddToCart(item)}
                    className="flex-1 flex items-center justify-center gap-1.5 bg-blue-600 text-white text-sm py-2 rounded-lg hover:bg-blue-700 transition-colors">
                    <HiOutlineShoppingCart size={16} /> Thêm vào giỏ
                  </button>
                  <button onClick={() => handleRemove(item.productId)}
                    className="p-2 text-red-500 hover:bg-red-50 rounded-lg transition-colors" title="Xóa khỏi yêu thích">
                    <HiOutlineTrash size={18} />
                  </button>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
