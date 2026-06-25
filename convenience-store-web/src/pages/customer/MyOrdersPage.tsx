import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import axiosClient from '../../api/axiosClient';
import useAuthStore from '../../stores/authStore';
import { formatCurrency, formatDate } from '../../utils/format';
import toast from 'react-hot-toast';

interface OrderItem {
  orderItemId: number;
  productId: number;
  productName: string;
  productImage: string | null;
  quantity: number;
  unitPrice: number;
  itemDiscount: number;
  lineTotal: number;
}

interface OrderDetail {
  orderId: number;
  orderType: string;
  status: string;
  subtotal: number;
  shippingFee: number;
  discountAmount: number;
  totalAmount: number;
  paymentMethod: string;
  paymentStatus: string;
  notes: string | null;
  qrCode: string | null;
  createdAt: string;
  completedAt: string | null;
  storeName: string;
  deliveryAddress: string | null;
  items: OrderItem[];
}

interface Order {
  orderId: number;
  status: string;
  totalAmount: number;
  paymentMethod: string;
  paymentStatus: string;
  createdAt: string;
  orderType?: string;
}

const statusMap: Record<string, { label: string; color: string; bg: string }> = {
  PENDING: { label: 'Chờ xác nhận', color: 'text-yellow-700', bg: 'bg-yellow-100' },
  CONFIRMED: { label: 'Đã xác nhận', color: 'text-blue-700', bg: 'bg-blue-100' },
  PROCESSING: { label: 'Đang xử lý', color: 'text-purple-700', bg: 'bg-purple-100' },
  SHIPPING: { label: 'Đang giao hàng', color: 'text-indigo-700', bg: 'bg-indigo-100' },
  COMPLETED: { label: 'Đã hoàn thành', color: 'text-green-700', bg: 'bg-green-100' },
  CANCELLED: { label: 'Đã hủy', color: 'text-red-700', bg: 'bg-red-100' },
};

export default function MyOrdersPage() {
  const { user, isAuthenticated } = useAuthStore();
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedOrder, setSelectedOrder] = useState<OrderDetail | null>(null);
  const [loadingDetail, setLoadingDetail] = useState(false);

  // Return Modal State
  const [showReturnModal, setShowReturnModal] = useState(false);
  const [returnItem, setReturnItem] = useState<OrderItem | null>(null);
  const [returnQty, setReturnQty] = useState(1);
  const [returnReason, setReturnReason] = useState('');
  const [submittingReturn, setSubmittingReturn] = useState(false);

  useEffect(() => {
    const fetchOrders = async () => {
      if (!user?.userId || !isAuthenticated) {
        setLoading(false);
        return;
      }
      setLoading(true);
      try {
        const res = await axiosClient.get('/Orders/my-orders');
        const data = res.data?.data || res.data;
        if (Array.isArray(data)) {
          setOrders(data);
        } else if (data?.items) {
          setOrders(data.items);
        }
      } catch (err) {
        console.error('Lỗi khi tải danh sách đơn hàng:', err);
      } finally {
        setLoading(false);
      }
    };
    fetchOrders();
  }, [user, isAuthenticated]);

  const fetchOrderDetail = async (orderId: number) => {
    setLoadingDetail(true);
    try {
      const res = await axiosClient.get(`/Orders/detail/${orderId}`);
      setSelectedOrder(res.data?.data || res.data);
    } catch (err) {
      console.error('Lỗi khi tải chi tiết đơn hàng:', err);
      toast.error('Không thể tải chi tiết đơn hàng!');
    } finally {
      setLoadingDetail(false);
    }
  };

  const handleCancelOrder = async (orderId: number) => {
    if (!window.confirm('Bạn có chắc chắn muốn hủy đơn hàng này?')) return;
    try {
      await axiosClient.post(`/Orders/${orderId}/cancel`);
      toast.success('Đã hủy đơn hàng!');
      setOrders(orders.map(o => o.orderId === orderId ? { ...o, status: 'CANCELLED' } : o));
      if (selectedOrder?.orderId === orderId) {
        setSelectedOrder({ ...selectedOrder, status: 'CANCELLED' });
      }
    } catch (err) {
      toast.error('Lỗi khi hủy đơn hàng!');
    }
  };

  const openReturnModal = (item: OrderItem) => {
    setReturnItem(item);
    setReturnQty(1);
    setReturnReason('');
    setShowReturnModal(true);
  };

  const submitReturn = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!returnItem || !user) return;
    if (returnQty < 1 || returnQty > returnItem.quantity) {
      toast.error('Số lượng trả không hợp lệ');
      return;
    }
    if (!returnReason.trim()) {
      toast.error('Vui lòng nhập lý do trả hàng');
      return;
    }

    setSubmittingReturn(true);
    try {
      await axiosClient.post('/Returns', {
        orderItemId: returnItem.orderItemId,
        customerId: user.userId,
        reason: returnReason,
        quantityReturn: returnQty
      });
      toast.success('Yêu cầu trả hàng đã được gửi thành công!');
      setShowReturnModal(false);
    } catch (err) {
      toast.error('Có lỗi xảy ra khi gửi yêu cầu (hoặc đã gửi rồi)');
    } finally {
      setSubmittingReturn(false);
    }
  };

  if (loading) {
    return (
      <div className="flex justify-center py-20">
        <div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div>
      </div>
    );
  }

  if (orders.length === 0) {
    return (
      <div className="max-w-3xl mx-auto px-4 py-16 text-center">
        <div className="text-6xl mb-4">📦</div>
        <h2 className="text-2xl font-bold text-gray-800 mb-2">Chưa có đơn hàng nào</h2>
        <p className="text-gray-500 mb-6">Bạn chưa thực hiện bất kỳ giao dịch nào.</p>
        <Link to="/products" className="bg-blue-600 text-white px-6 py-3 rounded-lg font-medium hover:bg-blue-700">
          Mua sắm ngay
        </Link>
      </div>
    );
  }

  return (
    <div className="max-w-6xl mx-auto px-4 py-8">
      <h1 className="text-2xl font-bold text-gray-800 mb-6">Lịch sử đơn hàng</h1>

      <div className="flex flex-col lg:flex-row gap-8">
        {/* Order List */}
        <div className="w-full lg:w-1/3 space-y-4 h-[calc(100vh-200px)] overflow-y-auto pr-2 custom-scrollbar">
          {orders.map((order) => {
            const status = statusMap[order.status] || { label: order.status, color: 'text-gray-700', bg: 'bg-gray-100' };
            const isSelected = selectedOrder?.orderId === order.orderId;

            return (
              <div
                key={order.orderId}
                onClick={() => fetchOrderDetail(order.orderId)}
                className={`p-4 rounded-xl border-2 cursor-pointer transition-all ${isSelected ? 'border-blue-500 bg-blue-50/50 shadow-md' : 'border-transparent bg-white shadow-sm hover:shadow-md'
                  }`}
              >
                <div className="flex justify-between items-start mb-2">
                  <span className="font-bold text-gray-800">#{order.orderId}</span>
                  <span className={`px-2.5 py-1 rounded-full text-xs font-semibold ${status.bg} ${status.color}`}>
                    {status.label}
                  </span>
                </div>
                <div className="text-sm text-gray-500 mb-3">{formatDate(order.createdAt)}</div>
                <div className="flex justify-between items-center pt-3 border-t">
                  <span className="text-gray-600 font-medium">Tổng tiền:</span>
                  <span className="text-lg font-bold text-blue-600">{formatCurrency(order.totalAmount)}</span>
                </div>
              </div>
            );
          })}
        </div>

        {/* Order Detail Panel */}
        <div className="w-full lg:w-2/3">
          {loadingDetail ? (
            <div className="bg-white rounded-2xl shadow-sm h-full min-h-[400px] flex items-center justify-center">
              <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full"></div>
            </div>
          ) : selectedOrder ? (
            <div className="bg-white rounded-2xl shadow-sm p-6 lg:p-8">
              <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center mb-6 pb-6 border-b gap-4">
                <div>
                  <h2 className="text-xl font-bold text-gray-800 mb-1">
                    Chi tiết đơn hàng #{selectedOrder.orderId}
                  </h2>
                  <p className="text-gray-500 text-sm">{formatDate(selectedOrder.createdAt)}</p>
                </div>
                {selectedOrder.status === 'PENDING' && (
                  <button
                    onClick={() => handleCancelOrder(selectedOrder.orderId)}
                    className="px-4 py-2 text-red-600 bg-red-50 hover:bg-red-100 rounded-lg font-medium transition-colors"
                  >
                    Hủy đơn hàng
                  </button>
                )}
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-8 mb-8">
                <div>
                  <h3 className="font-semibold text-gray-800 mb-3 text-lg">Thông tin giao hàng</h3>
                  <div className="space-y-2 text-gray-600">
                    <p><span className="font-medium">Loại đơn:</span> {selectedOrder.orderType === 'ONLINE' ? 'Giao tận nơi' : 'Lấy tại cửa hàng'}</p>
                    <p><span className="font-medium">Cửa hàng:</span> {selectedOrder.storeName}</p>
                    {selectedOrder.deliveryAddress && (
                      <p><span className="font-medium">Địa chỉ:</span> {selectedOrder.deliveryAddress}</p>
                    )}
                  </div>
                </div>
                <div>
                  <h3 className="font-semibold text-gray-800 mb-3 text-lg">Thanh toán</h3>
                  <div className="space-y-2 text-gray-600">
                    <p><span className="font-medium">Phương thức:</span> {selectedOrder.paymentMethod === 'COD' ? 'Thanh toán khi nhận hàng' : selectedOrder.paymentMethod}</p>
                    <p><span className="font-medium">Trạng thái:</span> {selectedOrder.paymentStatus === 'PAID' ? 'Đã thanh toán' : 'Chưa thanh toán'}</p>
                    {selectedOrder.notes && (
                      <p><span className="font-medium">Ghi chú:</span> {selectedOrder.notes}</p>
                    )}
                  </div>
                </div>
              </div>

              <h3 className="font-semibold text-gray-800 mb-4 text-lg">Sản phẩm ({selectedOrder.items.length})</h3>
              <div className="space-y-4 mb-8">
                {selectedOrder.items.map((item) => (
                  <div key={item.orderItemId} className="flex items-center gap-4 p-4 border rounded-xl hover:shadow-sm transition-shadow bg-gray-50/50">
                    <div className="w-16 h-16 bg-white rounded-lg border overflow-hidden flex-shrink-0">
                      {item.productImage ? (
                        <img src={item.productImage} alt={item.productName} className="w-full h-full object-cover" onError={(e) => { (e.target as HTMLImageElement).style.display = 'none'; }} />
                      ) : (
                        <div className="w-full h-full flex items-center justify-center text-gray-300 text-xl">📦</div>
                      )}
                    </div>
                    <div className="flex-1 min-w-0">
                      <Link to={`/products/${item.productId}`} className="font-medium text-gray-800 hover:text-blue-600 truncate block">
                        {item.productName}
                      </Link>
                      <div className="text-gray-500 text-sm mt-1">
                        {formatCurrency(item.unitPrice)} x {item.quantity}
                      </div>
                    </div>
                    <div className="text-right flex flex-col items-end">
                      <span className="font-bold text-gray-800">{formatCurrency(item.lineTotal)}</span>
                      {selectedOrder.status === 'COMPLETED' && (
                        <button 
                          onClick={() => openReturnModal(item)}
                          className="mt-2 text-xs font-medium text-blue-600 hover:text-blue-800 hover:underline"
                        >
                          Hoàn trả
                        </button>
                      )}
                    </div>
                  </div>
                ))}
              </div>

              <div className="border-t pt-6">
                <div className="w-full md:w-1/2 ml-auto space-y-3 text-sm">
                  <div className="flex justify-between">
                    <span className="text-gray-500">Tạm tính:</span>
                    <span className="font-medium text-gray-800">{formatCurrency(selectedOrder.subtotal)}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-gray-500">Phí giao hàng:</span>
                    <span className="font-medium text-gray-800">{formatCurrency(selectedOrder.shippingFee)}</span>
                  </div>
                  {selectedOrder.discountAmount > 0 && (
                    <div className="flex justify-between text-green-600">
                      <span>Giảm giá:</span>
                      <span className="font-medium">-{formatCurrency(selectedOrder.discountAmount)}</span>
                    </div>
                  )}
                  <div className="flex justify-between pt-3 border-t">
                    <span className="font-bold text-gray-800 text-base">Tổng cộng:</span>
                    <span className="font-bold text-blue-600 text-xl">{formatCurrency(selectedOrder.totalAmount)}</span>
                  </div>
                </div>
              </div>
            </div>
          ) : (
            <div className="bg-gray-50 rounded-2xl border-2 border-dashed border-gray-200 h-full min-h-[400px] flex flex-col items-center justify-center text-gray-400">
              <span className="text-6xl mb-4">👈</span>
              <p>Chọn một đơn hàng để xem chi tiết</p>
            </div>
          )}
        </div>
      </div>

      {/* Return Modal */}
      {showReturnModal && returnItem && (
        <div className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl w-full max-w-md overflow-hidden shadow-2xl animate-fade-in-up">
            <div className="p-6">
              <h2 className="text-xl font-bold text-gray-800 mb-4">Yêu cầu trả hàng</h2>
              
              <div className="flex gap-4 mb-6 p-4 bg-gray-50 rounded-xl border">
                <div className="w-16 h-16 bg-white rounded-lg border overflow-hidden flex-shrink-0">
                  {returnItem.productImage ? (
                    <img src={returnItem.productImage} alt={returnItem.productName} className="w-full h-full object-cover" />
                  ) : (
                    <div className="w-full h-full flex items-center justify-center text-gray-300">📦</div>
                  )}
                </div>
                <div>
                  <h3 className="font-medium text-gray-800 line-clamp-2">{returnItem.productName}</h3>
                  <p className="text-sm text-gray-500 mt-1">SL đã mua: {returnItem.quantity}</p>
                </div>
              </div>

              <form onSubmit={submitReturn}>
                <div className="mb-4">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Số lượng muốn trả</label>
                  <input
                    type="number"
                    min="1"
                    max={returnItem.quantity}
                    value={returnQty}
                    onChange={(e) => setReturnQty(Number(e.target.value))}
                    className="w-full px-4 py-2 rounded-lg border focus:ring-2 focus:ring-blue-500 outline-none"
                    required
                  />
                </div>
                <div className="mb-6">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Lý do trả hàng</label>
                  <textarea
                    value={returnReason}
                    onChange={(e) => setReturnReason(e.target.value)}
                    rows={3}
                    placeholder="Vui lòng cho biết lý do bạn muốn trả sản phẩm này..."
                    className="w-full px-4 py-2 rounded-lg border focus:ring-2 focus:ring-blue-500 outline-none resize-none"
                    required
                  />
                </div>
                <div className="flex gap-3">
                  <button
                    type="button"
                    onClick={() => setShowReturnModal(false)}
                    className="flex-1 px-4 py-2 rounded-lg font-medium bg-gray-100 text-gray-700 hover:bg-gray-200 transition-colors"
                  >
                    Hủy
                  </button>
                  <button
                    type="submit"
                    disabled={submittingReturn}
                    className="flex-1 px-4 py-2 rounded-lg font-medium bg-blue-600 text-white hover:bg-blue-700 disabled:opacity-50 transition-colors"
                  >
                    {submittingReturn ? 'Đang gửi...' : 'Gửi yêu cầu'}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      )}

    </div>
  );
}
