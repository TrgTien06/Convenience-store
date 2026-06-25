import { Link } from 'react-router-dom';
import { HiOutlineTrash, HiOutlineMinus, HiOutlinePlus } from 'react-icons/hi';
import useCartStore from '../../stores/cartStore';
import useAuthStore from '../../stores/authStore';
import { formatCurrency } from '../../utils/format';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-hot-toast/headless';
import { useEffect } from 'react';


export default function CartPage() {
  const { items, removeItem, updateQuantity, clearCart, getTotal } = useCartStore();
  const { isAuthenticated } = useAuthStore();
  const navigate = useNavigate();

  useEffect(() => {
  if (!isAuthenticated) {
    toast.error('Vui long dang nhap de xem gio hang!');
    navigate('/customer-login');
  }
}, [isAuthenticated, navigate]);

if (!isAuthenticated) {
  return null;
}
  if (items.length === 0) {
    return (
      <div className="max-w-3xl mx-auto px-4 py-16 text-center">
        <div className="text-6xl mb-4">🛒</div>
        <h2 className="text-2xl font-bold text-gray-800 mb-2">Giỏ hàng trong</h2>
        <p className="text-gray-500 mb-6">Bạn chưa thêm sản phẩm nào vào giỏ hàng</p>
        <Link to="/products" className="bg-blue-600 text-white px-6 py-3 rounded-lg font-medium hover:bg-blue-700">
          Tiếp tục mua sắm
        </Link>
      </div>
    );
  }

  return (
    <div className="max-w-4xl mx-auto px-4 py-6">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">🛒 Giỏ hàng ({items.length} sản phẩm)</h1>
        <button onClick={clearCart} className="text-sm text-red-500 hover:text-red-600">
          Xóa tất cả
        </button>
      </div>

      {/* Cart Items */}
      <div className="space-y-4 mb-6">
        {items.map((item) => (
          <div key={item.productId} className="bg-white rounded-xl shadow-sm p-4 flex items-center gap-4">
            {/* Image */}
            <div className="w-20 h-20 bg-gray-100 rounded-lg overflow-hidden flex-shrink-0">
              {item.imageUrl ? (
                <img src={item.imageUrl} alt={item.name} className="w-full h-full object-cover" onError={(e) => { (e.target as HTMLImageElement).style.display = 'none'; }} />
              ) : (
                <div className="w-full h-full flex items-center justify-center text-gray-300 text-2xl">📦</div>
              )}
            </div>

            {/* Info */}
            <div className="flex-1 min-w-0">
              <h3 className="font-medium text-gray-800 truncate">{item.name}</h3>
              <p className="text-blue-600 font-bold">{formatCurrency(item.unitPrice)}</p>
            </div>

            {/* Quantity */}
            <div className="flex items-center gap-2">
              <button
                onClick={() => updateQuantity(item.productId, item.quantity - 1)}
                className="w-8 h-8 flex items-center justify-center border rounded-lg hover:bg-gray-100"
              >
                <HiOutlineMinus size={16} />
              </button>
              <span className="w-8 text-center font-medium">{item.quantity}</span>
              <button
                onClick={() => updateQuantity(item.productId, item.quantity + 1)}
                className="w-8 h-8 flex items-center justify-center border rounded-lg hover:bg-gray-100"
              >
                <HiOutlinePlus size={16} />
              </button>
            </div>

            {/* Line Total */}
            <div className="text-right w-28">
              <p className="font-bold text-gray-800">{formatCurrency(item.unitPrice * item.quantity)}</p>
            </div>

            {/* Remove */}
            <button
              onClick={() => removeItem(item.productId)}
              className="p-2 text-red-500 hover:bg-red-50 rounded-lg"
            >
              <HiOutlineTrash size={20} />
            </button>
          </div>
        ))}
      </div>

      {/* Summary */}
      <div className="bg-white rounded-xl shadow-sm p-6">
        <div className="flex justify-between items-center mb-4">
          <span className="text-gray-600">Tạm tính:</span>
          <span className="text-xl font-bold text-gray-800">{formatCurrency(getTotal())}</span>
        </div>
        <div className="flex justify-between items-center mb-4">
          <span className="text-gray-600">Phí giao hàng:</span>
          <span className="text-gray-800">Tính khi đặt hàng</span>
        </div>
        <div className="border-t pt-4 flex justify-between items-center mb-6">
          <span className="text-lg font-bold text-gray-800">Tổng cộng:</span>
          <span className="text-2xl font-bold text-blue-600">{formatCurrency(getTotal())}</span>
        </div>
        <div className="flex gap-3">
          <Link to="/products" className="flex-1 text-center bg-gray-200 text-gray-800 py-3 rounded-lg font-medium hover:bg-gray-300">
            Tiếp tục mua sắm
          </Link>
          <Link to="/checkout" className="flex-1 text-center bg-blue-600 text-white py-3 rounded-lg font-medium hover:bg-blue-700">
            Đặt hàng
          </Link>
        </div>
      </div>
    </div>
  );
}
