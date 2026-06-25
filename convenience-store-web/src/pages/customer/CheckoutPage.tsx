import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import toast from 'react-hot-toast';
import useCartStore from '../../stores/cartStore';
import useAuthStore from '../../stores/authStore';
import axiosClient from '../../api/axiosClient';
import { formatCurrency } from '../../utils/format';

export default function CheckoutPage() {
  const { items, getTotal, clearCart } = useCartStore();
  const { isAuthenticated, user } = useAuthStore();
  const navigate = useNavigate();

  const [form, setForm] = useState({
    fullName: user?.fullName || '',
    phone: user?.phone || '',
    address: '',
    district: '',
    city: 'TP.HCM',
    notes: '',
    paymentMethod: 'COD',
  });
  const [submitting, setSubmitting] = useState(false);
  const [couponCode, setCouponCode] = useState('');
  const [couponDiscount, setCouponDiscount] = useState(0);
  const [couponMessage, setCouponMessage] = useState('');
  const [couponValid, setCouponValid] = useState(false);
  const [applyingCoupon, setApplyingCoupon] = useState(false);

  if (items.length === 0) {
    return (
      <div className="max-w-3xl mx-auto px-4 py-16 text-center">
        <div className="text-6xl mb-4">📭</div>
        <h2 className="text-2xl font-bold text-gray-800 mb-2">Giỏ hàng trống</h2>
        <p className="text-gray-500 mb-6">Vui lòng thêm sản phẩm trước khi đặt hàng</p>
        <Link to="/products" className="bg-blue-600 text-white px-6 py-3 rounded-lg font-medium hover:bg-blue-700">
          Xem sản phẩm
        </Link>
      </div>
    );
  }

  const isOnline = !!form.address.trim();
  const shippingFee = isOnline ? 15000 : 0;
  const total = getTotal() + shippingFee - couponDiscount;

  const applyCoupon = async () => {
    if (!couponCode.trim()) { toast.error('Vui lòng nhập mã giảm giá'); return; }
    if (!user?.userId) { toast.error('Vui lòng đăng nhập'); return; }
    setApplyingCoupon(true);
    try {
      const res = await axiosClient.post('/Coupons/validate', {
        code: couponCode.trim(),
        customerId: user.userId,
        orderTotal: getTotal() + shippingFee,
      });
      const result = res.data?.data;
      if (result?.isValid) {
        setCouponDiscount(result.discountAmount);
        setCouponMessage(`Giảm ${formatCurrency(result.discountAmount)}`);
        setCouponValid(true);
        toast.success('Áp dụng mã giảm giá thành công! 🎉');
      } else {
        setCouponDiscount(0);
        setCouponMessage(result?.message || 'Mã không hợp lệ');
        setCouponValid(false);
      }
    } catch {
      setCouponMessage('Có lỗi xảy ra');
      setCouponValid(false);
    }
    setApplyingCoupon(false);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!form.fullName || !form.phone) {
      toast.error('Vui long nhap ho ten va so dien thoai!');
      return;
    }

    if (!isAuthenticated) {
      toast.error('Vui long dang nhap truoc khi dat hang!');
      navigate('/customer-login');
      return;
    }

    setSubmitting(true);
    try {
      let deliveryAddressId: number | null = null;

      // Neu co dia chi -> tao address truoc, roi dat don ONLINE
      if (isOnline) {
        const addrRes = await axiosClient.post('/CustomerAddresses/quick', {
          street: form.address.trim(),
          district: form.district.trim() || null,
          city: form.city.trim() || 'TP.HCM',
        });

        deliveryAddressId = addrRes.data?.data?.addressId;

        if (!deliveryAddressId) {
          toast.error('Khong the tao dia chi giao hang!');
          setSubmitting(false);
          return;
        }
      }

      const orderData = {
        storeId: 1,
        orderType: isOnline ? 'ONLINE' : 'OFFLINE',
        paymentMethod: form.paymentMethod,
        deliveryAddressId: deliveryAddressId,
        notes: form.notes || null,
        couponCode: couponValid ? couponCode : null,
        items: items.map((item) => ({
          productId: item.productId,
          quantity: item.quantity,
          lotId: null,
        })),
      };

      console.log('Order data:', JSON.stringify(orderData));
      const res = await axiosClient.post('/Orders', orderData);
      console.log('Order response:', res.data);
      toast.success('Dat hang thanh cong! 🎉');
      clearCart();
      navigate('/order-success');
    } catch (err: any) {
      console.log('Order error status:', err.response?.status);
      console.log('Order error data:', JSON.stringify(err.response?.data));
      const errData = err.response?.data;
      let msg = 'Đặt hàng thất bại. Vui lòng thử lại!';
      if (errData?.message) {
        msg = errData.message;
      } else if (errData?.errors) {
        const allErrors = Object.values(errData.errors).flat();
        msg = (allErrors as string[]).join(', ');
      }
      toast.error(msg);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="max-w-4xl mx-auto px-4 py-6">
      <h1 className="text-2xl font-bold text-gray-800 mb-6">💳 Đặt hàng</h1>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Form */}
        <div className="lg:col-span-2">
          <form onSubmit={handleSubmit} className="bg-white rounded-xl shadow-sm p-6 space-y-4">
            <h2 className="text-lg font-semibold text-gray-700 mb-2">📋 Thông tin giao hàng</h2>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Họ tên *</label>
                <input
                  type="text"
                  value={form.fullName}
                  onChange={(e) => setForm({ ...form, fullName: e.target.value })}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
                  required
                />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Số điện thoại *</label>
                <input
                  type="tel"
                  value={form.phone}
                  onChange={(e) => setForm({ ...form, phone: e.target.value })}
                  placeholder="0901234567"
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Địa chỉ giao hàng {isOnline && <span className="text-blue-600 text-xs">(Đơn hàng ONLINE)</span>}
              </label>
              <input
                type="text"
                value={form.address}
                onChange={(e) => setForm({ ...form, address: e.target.value })}
                placeholder="So nha, ten duong..."
                className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
              <p className="text-xs text-gray-400 mt-1">Để trống = Mua tại cửa hàng (không tính phí ship)</p>
            </div>

            {isOnline && (
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Quận/Huyện</label>
                  <input
                    type="text"
                    value={form.district}
                    onChange={(e) => setForm({ ...form, district: e.target.value })}
                      placeholder="VD: Thủ Đức"
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Thành phố</label>
                  <input
                    type="text"
                    value={form.city}
                    onChange={(e) => setForm({ ...form, city: e.target.value })}
                    placeholder="TP.HCM"
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
              </div>
            )}

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Ghi chú</label>
              <textarea
                value={form.notes}
                onChange={(e) => setForm({ ...form, notes: e.target.value })}
                placeholder="Ghi chú cho đơn hàng..."
                className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 h-20 resize-none"
              />
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">Phương thức thanh toán</label>
              <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
                {[
                  { value: 'COD', label: '💵 Tiền mặt' },
                  { value: 'MOMO', label: '📱 MoMo' },
                  { value: 'VNPAY', label: '🏦 VNPay' },
                  { value: 'CASH', label: '💰 Cash' },
                ].map((method) => (
                  <label
                    key={method.value}
                    className={`flex items-center justify-center p-3 border rounded-lg cursor-pointer transition-colors ${
                      form.paymentMethod === method.value
                        ? 'border-blue-500 bg-blue-50 text-blue-700'
                        : 'border-gray-300 hover:border-gray-400'
                    }`}
                  >
                    <input
                      type="radio"
                      name="paymentMethod"
                      value={method.value}
                      checked={form.paymentMethod === method.value}
                      onChange={(e) => setForm({ ...form, paymentMethod: e.target.value })}
                      className="sr-only"
                    />
                    <span className="text-sm font-medium">{method.label}</span>
                  </label>
                ))}
              </div>
            </div>

            <button
              type="submit"
              disabled={submitting}
              className="w-full bg-blue-600 text-white py-3 rounded-lg font-semibold text-lg hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {submitting ? 'Đang xử lý...' : `Đặt hàng - ${formatCurrency(total)}`}
            </button>
          </form>
        </div>

        {/* Order Summary */}
        <div>
          <div className="bg-white rounded-xl shadow-sm p-6 sticky top-20">
            <h2 className="text-lg font-semibold text-gray-700 mb-4">🛒 Đơn hàng của bạn</h2>
            <div className="space-y-3 mb-4">
              {items.map((item) => (
                <div key={item.productId} className="flex justify-between text-sm">
                  <span className="text-gray-600 truncate flex-1 mr-2">
                    {item.name} x{item.quantity}
                  </span>
                  <span className="font-medium text-gray-800 whitespace-nowrap">
                    {formatCurrency(item.unitPrice * item.quantity)}
                  </span>
                </div>
              ))}
            </div>
            <div className="border-t pt-3 space-y-2">
              <div className="flex justify-between text-sm">
                <span className="text-gray-500">Tạm tính:</span>
                <span>{formatCurrency(getTotal())}</span>
              </div>
              <div className="flex justify-between text-sm">
                <span className="text-gray-500">Phí giao hàng:</span>
                <span>{shippingFee > 0 ? formatCurrency(shippingFee) : 'Miễn phí'}</span>
              </div>
              {isOnline && (
                <div className="flex justify-between text-sm">
                  <span className="text-gray-500">Loại:</span>
                  <span className="text-blue-600 font-medium">🚚 Giao hàng</span>
                </div>
              )}
              {!isOnline && (
                <div className="flex justify-between text-sm">
                  <span className="text-gray-500">Loại:</span>
                  <span className="text-blue-600 font-medium">🏪 Mua tại cửa hàng</span>
                </div>
              )}
              {/* Coupon Input */}
              <div className="border-t pt-3 mb-3">
                <label className="block text-sm font-medium text-gray-700 mb-1.5">🎫 Mã giảm giá</label>
                <div className="flex gap-2">
                  <input
                    type="text"
                    value={couponCode}
                    onChange={(e) => { setCouponCode(e.target.value.toUpperCase()); setCouponMessage(''); setCouponValid(false); setCouponDiscount(0); }}
                    placeholder="Nhập mã..."
                    className="flex-1 px-3 py-2 border border-gray-300 rounded-lg text-sm font-mono focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                  <button
                    type="button"
                    onClick={applyCoupon}
                    disabled={applyingCoupon}
                    className="px-4 py-2 bg-green-600 text-white rounded-lg text-sm font-medium hover:bg-green-700 disabled:opacity-50"
                  >
                    {applyingCoupon ? '...' : 'Áp dụng'}
                  </button>
                </div>
                {couponMessage && (
                  <p className={`text-xs mt-1.5 ${couponValid ? 'text-green-600' : 'text-red-500'}`}>
                    {couponValid ? '✅' : '❌'} {couponMessage}
                  </p>
                )}
              </div>

              {couponDiscount > 0 && (
                <div className="flex justify-between text-sm text-green-600">
                  <span>🎫 Giảm giá:</span>
                  <span className="font-medium">-{formatCurrency(couponDiscount)}</span>
                </div>
              )}
              <div className="flex justify-between font-bold text-lg border-t pt-2">
                <span>Tổng:</span>
                <span className="text-blue-600">{formatCurrency(total)}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
