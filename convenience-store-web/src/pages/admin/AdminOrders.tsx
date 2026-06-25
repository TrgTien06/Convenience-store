import { useState, useEffect } from 'react';
import { HiOutlineEye, HiOutlineCheck, HiOutlineX } from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import { formatCurrency, formatDate } from '../../utils/format';

interface OrderItem {
  orderItemId: number;
  productId: number;
  productName?: string;
  quantity: number;
  unitPrice: number;
  itemDiscount: number;
  lineTotal: number;
}

interface Order {
  orderId: number;
  customerId: number;
  customerName?: string;
  storeId: number;
  orderType: string;
  status: string;
  subtotal: number;
  shippingFee: number;
  discountAmount: number;
  totalAmount: number;
  paymentMethod: string;
  paymentStatus: string;
  notes: string;
  createdAt: string;
  completedAt: string | null;
  items?: OrderItem[];
}

export default function AdminOrders() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedOrder, setSelectedOrder] = useState<Order | null>(null);
  const [statusFilter, setStatusFilter] = useState('');

  const fetchOrders = async () => {
    setLoading(true);
    try {
      const params: any = {};
      if (statusFilter) params.status = statusFilter;

      const res = await axiosClient.get('/Orders', { params });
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
      setOrders(items);
    } catch (err) {
      console.error('Fetch orders error:', err);
      toast.error('Không thể tải đơn hàng!');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchOrders();
  }, [statusFilter]);

  const handleUpdateStatus = async (orderId: number, newStatus: string) => {
    try {
      await axiosClient.patch(`/Orders/${orderId}/status`, { status: newStatus });
      toast.success(`Đã cập nhật trạng thái: ${newStatus}`);
      fetchOrders();
      setSelectedOrder(null);
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi cập nhật trạng thái');
    }
  };

  const viewDetail = async (order: Order) => {
    try {
      const res = await axiosClient.get(`/Orders/${order.orderId}`);
      const data = res.data?.data || res.data;
      setSelectedOrder(data);
    } catch {
      setSelectedOrder(order);
    }
  };

  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      PENDING: 'bg-yellow-100 text-yellow-700',
      CONFIRMED: 'bg-blue-100 text-blue-700',
      PREPARING: 'bg-indigo-100 text-indigo-700',
      READY: 'bg-cyan-100 text-cyan-700',
      DELIVERING: 'bg-purple-100 text-purple-700',
      COMPLETED: 'bg-blue-100 text-blue-700',
      CANCELLED: 'bg-red-100 text-red-700',
    };
    return colors[status] || 'bg-gray-100 text-gray-700';
  };

  const getPaymentColor = (status: string) => {
    if (status === 'PAID') return 'text-blue-600';
    if (status === 'REFUNDED') return 'text-orange-600';
    return 'text-red-600';
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">🛒 Quản lý đơn hàng</h1>
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="input-field w-48"
        >
          <option value="">Tất cả trạng thái</option>
          <option value="PENDING">Chờ xử lý</option>
          <option value="CONFIRMED">Đã xác nhận</option>
          <option value="PREPARING">Đang chuẩn bị</option>
          <option value="READY">Sẵn sàng</option>
          <option value="DELIVERING">Đang giao</option>
          <option value="COMPLETED">Hoàn thành</option>
          <option value="CANCELLED">Đã hủy</option>
        </select>
      </div>

      {/* Orders Table */}
      <div className="card overflow-x-auto">
        {loading ? (
          <div className="text-center py-10">
            <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full mx-auto"></div>
          </div>
        ) : orders.length === 0 ? (
          <p className="text-center py-10 text-gray-500">Chưa có đơn hàng nào</p>
        ) : (
          <table className="w-full">
            <thead>
              <tr className="border-b border-gray-200">
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">#</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Khách hàng</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Loại</th>
                <th className="text-right py-3 px-4 text-sm font-semibold text-gray-600">Tổng tiền</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Thanh toán</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Trạng thái</th>
                <th className="text-left py-3 px-4 text-sm font-semibold text-gray-600">Ngày tạo</th>
                <th className="text-center py-3 px-4 text-sm font-semibold text-gray-600">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {orders.map((order) => (
                <tr key={order.orderId} className="border-b border-gray-100 hover:bg-gray-50">
                  <td className="py-3 px-4 text-sm font-medium text-gray-800">#{order.orderId}</td>
                  <td className="py-3 px-4 text-sm text-gray-600">
                    {order.customerName || `KH #${order.customerId}`}
                  </td>
                  <td className="py-3 px-4 text-center">
                    <span className={`px-2 py-1 rounded-full text-xs ${order.orderType === 'ONLINE' ? 'bg-blue-100 text-blue-700' : 'bg-gray-100 text-gray-700'}`}>
                      {order.orderType}
                    </span>
                  </td>
                  <td className="py-3 px-4 text-right font-medium text-blue-600">
                    {formatCurrency(order.totalAmount)}
                  </td>
                  <td className="py-3 px-4 text-center">
                    <span className={`text-xs font-medium ${getPaymentColor(order.paymentStatus)}`}>
                      {order.paymentStatus}
                    </span>
                  </td>
                  <td className="py-3 px-4 text-center">
                    <span className={`px-2 py-1 rounded-full text-xs font-medium ${getStatusColor(order.status)}`}>
                      {order.status}
                    </span>
                  </td>
                  <td className="py-3 px-4 text-sm text-gray-500">{formatDate(order.createdAt)}</td>
                  <td className="py-3 px-4">
                    <div className="flex items-center justify-center gap-1">
                      <button
                        onClick={() => viewDetail(order)}
                        className="p-2 text-blue-600 hover:bg-blue-50 rounded-lg"
                        title="Xem chi tiet"
                      >
                        <HiOutlineEye size={18} />
                      </button>
                      {order.status === 'PENDING' && (
                        <>
                          <button
                            onClick={() => handleUpdateStatus(order.orderId, 'CONFIRMED')}
                            className="p-2 text-blue-600 hover:bg-blue-50 rounded-lg"
                            title="Xac nhan"
                          >
                            <HiOutlineCheck size={18} />
                          </button>
                          <button
                            onClick={() => handleUpdateStatus(order.orderId, 'CANCELLED')}
                            className="p-2 text-red-600 hover:bg-red-50 rounded-lg"
                            title="Huy don"
                          >
                            <HiOutlineX size={18} />
                          </button>
                        </>
                      )}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* Order Detail Modal */}
      {selectedOrder && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl w-full max-w-lg max-h-[80vh] overflow-y-auto">
            <div className="flex items-center justify-between p-6 border-b">
              <h2 className="text-xl font-bold text-gray-800">📋 Đơn hàng #{selectedOrder.orderId}</h2>
              <button onClick={() => setSelectedOrder(null)} className="p-2 hover:bg-gray-100 rounded-lg">
                <HiOutlineX size={24} />
              </button>
            </div>
            <div className="p-6 space-y-4">
              <div className="grid grid-cols-2 gap-3 text-sm">
                <div><span className="text-gray-500">Khách hàng:</span> <strong>{selectedOrder.customerName || `#${selectedOrder.customerId}`}</strong></div>
                <div><span className="text-gray-500">Loại:</span> <strong>{selectedOrder.orderType}</strong></div>
                <div><span className="text-gray-500">Trạng thái:</span> <span className={`px-2 py-1 rounded-full text-xs font-medium ${getStatusColor(selectedOrder.status)}`}>{selectedOrder.status}</span></div>
                <div><span className="text-gray-500">Thanh toán:</span> <strong>{selectedOrder.paymentMethod}</strong> ({selectedOrder.paymentStatus})</div>
                <div><span className="text-gray-500">Tạm tính:</span> {formatCurrency(selectedOrder.subtotal)}</div>
                <div><span className="text-gray-500">Phí ship:</span> {formatCurrency(selectedOrder.shippingFee)}</div>
                <div><span className="text-gray-500">Giảm giá:</span> {formatCurrency(selectedOrder.discountAmount)}</div>
                <div><span className="text-gray-500">Tổng:</span> <strong className="text-blue-600">{formatCurrency(selectedOrder.totalAmount)}</strong></div>
              </div>

              {selectedOrder.notes && (
                <div className="p-3 bg-yellow-50 rounded-lg text-sm">
                  <strong>Ghi chú:</strong> {selectedOrder.notes}
                </div>
              )}

              {selectedOrder.items && selectedOrder.items.length > 0 && (
                <div>
                  <h3 className="font-semibold text-gray-700 mb-2">Sản phẩm:</h3>
                  <div className="space-y-2">
                    {selectedOrder.items.map((item) => (
                      <div key={item.orderItemId} className="flex justify-between items-center p-2 bg-gray-50 rounded-lg text-sm">
                        <div>
                          <span className="font-medium">{item.productName || `Product #${item.productId}`}</span>
                          <span className="text-gray-500 ml-2">x{item.quantity}</span>
                        </div>
                        <span className="font-medium">{formatCurrency(item.lineTotal)}</span>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {/* Action Buttons */}
              <div className="flex gap-3 pt-4 border-t">
                {selectedOrder.status === 'PENDING' && (
                  <>
                    <button onClick={() => handleUpdateStatus(selectedOrder.orderId, 'CONFIRMED')} className="btn-primary flex-1">
                      ✅ Xác nhận đơn
                    </button>
                    <button onClick={() => handleUpdateStatus(selectedOrder.orderId, 'CANCELLED')} className="btn-danger flex-1">
                      ❌ Hủy đơn
                    </button>
                  </>
                )}
                {selectedOrder.status === 'CONFIRMED' && (
                  <button onClick={() => handleUpdateStatus(selectedOrder.orderId, 'PREPARING')} className="btn-primary flex-1">
                    🔄 Bắt đầu chuẩn bị
                  </button>
                )}
                {selectedOrder.status === 'PREPARING' && (
                  <button onClick={() => handleUpdateStatus(selectedOrder.orderId, 'READY')} className="btn-primary flex-1">
                    ✅ Sẵn sàng giao
                  </button>
                )}
                {selectedOrder.status === 'READY' && (
                  <button onClick={() => handleUpdateStatus(selectedOrder.orderId, 'DELIVERING')} className="btn-primary flex-1">
                    🚚 Bắt đầu giao
                  </button>
                )}
                {selectedOrder.status === 'DELIVERING' && (
                  <button onClick={() => handleUpdateStatus(selectedOrder.orderId, 'COMPLETED')} className="btn-primary flex-1">
                    ✅ Hoàn thành
                  </button>
                )}
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
