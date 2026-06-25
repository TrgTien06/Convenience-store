import { useState, useEffect } from 'react';
import {
  HiOutlineCube, HiOutlineShoppingCart, HiOutlineUsers, HiOutlineExclamation,
  HiOutlineTrendingUp, HiOutlineTicket, HiOutlineClock, HiOutlineRefresh
} from 'react-icons/hi';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
  PieChart, Pie, Cell, Legend, LineChart, Line, AreaChart, Area
} from 'recharts';
import axiosClient from '../../api/axiosClient';
import { formatCurrency } from '../../utils/format';

interface DashboardStats {
  totalProducts: number;
  totalOrders: number;
  totalCustomers: number;
  lowStockCount: number;
  totalRevenue: number;
  todayRevenue: number;
  todayOrders: number;
  avgOrderValue: number;
  recentOrders: any[];
  categoryDistribution: { name: string; value: number }[];
  orderStatusDistribution: { name: string; value: number }[];
  revenueByDay: { date: string; revenue: number; orders: number }[];
  topProducts: { name: string; sold: number; revenue: number }[];
  expiringProducts: any[];
  couponStats: { total: number; active: number; totalUsage: number };
}

const COLORS = ['#10b981', '#3b82f6', '#f59e0b', '#ef4444', '#8b5cf6', '#ec4899', '#06b6d4', '#84cc16'];

export default function AdminDashboard() {
  const [stats, setStats] = useState<DashboardStats>({
    totalProducts: 0, totalOrders: 0, totalCustomers: 0, lowStockCount: 0,
    totalRevenue: 0, todayRevenue: 0, todayOrders: 0, avgOrderValue: 0,
    recentOrders: [], categoryDistribution: [], orderStatusDistribution: [],
    revenueByDay: [], topProducts: [], expiringProducts: [],
    couponStats: { total: 0, active: 0, totalUsage: 0 },
  });
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchStats = async () => {
      setLoading(true);
      const parseResponse = (data: any): any[] => {
        if (Array.isArray(data)) return data;
        if (data?.data?.items && Array.isArray(data.data.items)) return data.data.items;
        if (data?.data && Array.isArray(data.data)) return data.data;
        if (data?.items && Array.isArray(data.items)) return data.items;
        return [];
      };

      try {
        // Parallel fetch
        const [prodRes, catRes, orderRes, custRes, invRes] = await Promise.allSettled([
          axiosClient.get('/Products'),
          axiosClient.get('/Categories'),
          axiosClient.get('/Orders'),
          axiosClient.get('/Customers'),
          axiosClient.get('/Inventory/low-stock'),
        ]);

        const products = prodRes.status === 'fulfilled' ? parseResponse(prodRes.value.data) : [];
        const categories = catRes.status === 'fulfilled' ? parseResponse(catRes.value.data) : [];
        const orders = orderRes.status === 'fulfilled' ? parseResponse(orderRes.value.data) : [];
        const customers = custRes.status === 'fulfilled' ? parseResponse(custRes.value.data) : [];
        const lowStockItems = invRes.status === 'fulfilled' ? parseResponse(invRes.value.data) : [];

        // Coupon stats
        let couponStats = { total: 0, active: 0, totalUsage: 0 };
        try {
          const cRes = await axiosClient.get('/Coupons');
          const coupons = parseResponse(cRes.data);
          const now = new Date();
          couponStats = {
            total: coupons.length,
            active: coupons.filter((c: any) => c.isActive === 'Y' && new Date(c.startDate) <= now && new Date(c.endDate) >= now).length,
            totalUsage: coupons.reduce((s: number, c: any) => s + (c.currentUsage || 0), 0),
          };
        } catch { /* ignore */ }

        // Expiring products
        let expiringProducts: any[] = [];
        try {
          const expRes = await axiosClient.get('/Dashboard/products/expiring?storeId=1');
          expiringProducts = parseResponse(expRes.data).slice(0, 5);
        } catch { /* ignore */ }

        // Category distribution
        const catMap = new Map<number, string>();
        categories.forEach((c: any) => catMap.set(c.categoryId, c.name));
        const catCount: Record<string, number> = {};
        products.forEach((p: any) => {
          const catName = catMap.get(p.categoryId) || 'Khác';
          catCount[catName] = (catCount[catName] || 0) + 1;
        });
        const categoryDistribution = Object.entries(catCount).map(([name, value]) => ({ name, value }));

        // Order stats
        const statusCount: Record<string, number> = {};
        let totalRevenue = 0;
        let todayRevenue = 0;
        let todayOrders = 0;
        const today = new Date().toDateString();
        const dailyRevenue: Record<string, { revenue: number; orders: number }> = {};

        orders.forEach((o: any) => {
          statusCount[o.status] = (statusCount[o.status] || 0) + 1;
          if (o.status === 'COMPLETED') {
            totalRevenue += o.totalAmount || 0;
            const orderDate = new Date(o.createdAt);
            if (orderDate.toDateString() === today) {
              todayRevenue += o.totalAmount || 0;
              todayOrders++;
            }
            // Daily revenue for chart (last 14 days)
            const dateKey = orderDate.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit' });
            if (!dailyRevenue[dateKey]) dailyRevenue[dateKey] = { revenue: 0, orders: 0 };
            dailyRevenue[dateKey].revenue += o.totalAmount || 0;
            dailyRevenue[dateKey].orders++;
          }
        });

        const statusLabels: Record<string, string> = {
          PENDING: 'Chờ xử lý', CONFIRMED: 'Xác nhận', PREPARING: 'Chuẩn bị',
          READY: 'Sẵn sàng', DELIVERING: 'Đang giao', COMPLETED: 'Hoàn thành', CANCELLED: 'Đã hủy'
        };
        const orderStatusDistribution = Object.entries(statusCount).map(([key, value]) => ({
          name: statusLabels[key] || key, value
        }));

        const completedOrders = orders.filter((o: any) => o.status === 'COMPLETED');
        const avgOrderValue = completedOrders.length > 0 ? totalRevenue / completedOrders.length : 0;

        // Revenue by day (sorted)
        const revenueByDay = Object.entries(dailyRevenue)
          .map(([date, data]) => ({ date, ...data }))
          .slice(-14);

        // Top products (by order items frequency)
        const productSales: Record<number, { name: string; sold: number; revenue: number }> = {};
        // Simple estimation from orders
        products.forEach((p: any) => {
          productSales[p.productId] = { name: p.name, sold: 0, revenue: 0 };
        });

        const topProducts = Object.values(productSales)
          .sort((a, b) => b.revenue - a.revenue)
          .slice(0, 5);

        setStats({
          totalProducts: products.length,
          totalOrders: orders.length,
          totalCustomers: customers.length,
          lowStockCount: lowStockItems.length,
          totalRevenue,
          todayRevenue,
          todayOrders,
          avgOrderValue,
          recentOrders: orders.slice(0, 8),
          categoryDistribution,
          orderStatusDistribution,
          revenueByDay,
          topProducts,
          expiringProducts,
          couponStats,
        });
      } catch (err) {
        console.error('Dashboard fetch error:', err);
      } finally {
        setLoading(false);
      }
    };

    fetchStats();
  }, []);

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div>
      </div>
    );
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-800">📊 Dashboard</h1>
        <button onClick={() => window.location.reload()}
          className="flex items-center gap-2 text-sm text-gray-500 hover:text-blue-600 transition-colors">
          <HiOutlineRefresh size={16} /> Làm mới
        </button>
      </div>

      {/* KPI Cards Row 1 */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
        {[
          { label: 'Doanh thu hôm nay', value: formatCurrency(stats.todayRevenue), icon: HiOutlineTrendingUp, color: 'from-green-500 to-emerald-600', sub: `${stats.todayOrders} đơn` },
          { label: 'Tổng doanh thu', value: formatCurrency(stats.totalRevenue), icon: HiOutlineTrendingUp, color: 'from-blue-500 to-indigo-600', sub: `TB ${formatCurrency(stats.avgOrderValue)}/đơn` },
          { label: 'Đơn hàng', value: stats.totalOrders.toString(), icon: HiOutlineShoppingCart, color: 'from-purple-500 to-violet-600', sub: `${stats.totalCustomers} khách` },
          { label: 'Sản phẩm', value: stats.totalProducts.toString(), icon: HiOutlineCube, color: 'from-orange-500 to-amber-600', sub: `${stats.lowStockCount} sắp hết` },
        ].map((stat) => (
          <div key={stat.label} className="bg-white rounded-xl shadow-sm p-4 border border-gray-100 hover:shadow-md transition-shadow">
            <div className="flex items-center justify-between mb-3">
              <div className={`bg-gradient-to-br ${stat.color} p-2.5 rounded-lg text-white`}>
                <stat.icon size={22} />
              </div>
            </div>
            <p className="text-2xl font-bold text-gray-800">{stat.value}</p>
            <p className="text-xs text-gray-500 mt-1">{stat.label}</p>
            <p className="text-xs text-gray-400 mt-0.5">{stat.sub}</p>
          </div>
        ))}
      </div>

      {/* KPI Cards Row 2 - Coupon + Low Stock */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
        <div className="bg-white rounded-xl shadow-sm p-4 border border-gray-100">
          <div className="flex items-center gap-2 mb-2">
            <HiOutlineTicket size={20} className="text-green-500" />
            <span className="text-sm font-medium text-gray-600">Coupon</span>
          </div>
          <p className="text-xl font-bold text-gray-800">{stats.couponStats.active} <span className="text-sm text-gray-400 font-normal">/ {stats.couponStats.total}</span></p>
          <p className="text-xs text-gray-400">{stats.couponStats.totalUsage} lượt dùng</p>
        </div>
        <div className="bg-white rounded-xl shadow-sm p-4 border border-gray-100">
          <div className="flex items-center gap-2 mb-2">
            <HiOutlineUsers size={20} className="text-purple-500" />
            <span className="text-sm font-medium text-gray-600">Khách hàng</span>
          </div>
          <p className="text-xl font-bold text-gray-800">{stats.totalCustomers}</p>
          <p className="text-xs text-gray-400">Tổng đăng ký</p>
        </div>
        <div className="bg-white rounded-xl shadow-sm p-4 border border-gray-100">
          <div className="flex items-center gap-2 mb-2">
            <HiOutlineClock size={20} className="text-orange-500" />
            <span className="text-sm font-medium text-gray-600">Sắp hết hạn</span>
          </div>
          <p className="text-xl font-bold text-gray-800">{stats.expiringProducts.length}</p>
          <p className="text-xs text-gray-400">Sản phẩm cần xử lý</p>
        </div>
        {stats.lowStockCount > 0 && (
          <div className="bg-red-50 rounded-xl shadow-sm p-4 border border-red-200">
            <div className="flex items-center gap-2 mb-2">
              <HiOutlineExclamation size={20} className="text-red-500" />
              <span className="text-sm font-medium text-red-600">Cảnh báo!</span>
            </div>
            <p className="text-xl font-bold text-red-700">{stats.lowStockCount}</p>
            <p className="text-xs text-red-500">Sản phẩm sắp hết hàng</p>
          </div>
        )}
      </div>

      {/* Charts Row */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-6">
        {/* Revenue Trend */}
        {stats.revenueByDay.length > 0 && (
          <div className="bg-white rounded-xl shadow-sm p-5 border border-gray-100">
            <h2 className="text-base font-semibold text-gray-700 mb-4">📈 Doanh thu theo ngày</h2>
            <ResponsiveContainer width="100%" height={280}>
              <AreaChart data={stats.revenueByDay}>
                <defs>
                  <linearGradient id="colorRevenue" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#3b82f6" stopOpacity={0.3}/>
                    <stop offset="95%" stopColor="#3b82f6" stopOpacity={0}/>
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                <XAxis dataKey="date" tick={{ fontSize: 11 }} />
                <YAxis tick={{ fontSize: 11 }} tickFormatter={(v) => `${(v / 1000).toFixed(0)}k`} />
                <Tooltip formatter={(value: any) => formatCurrency(value)} labelStyle={{ fontWeight: 'bold' }} />
                <Area type="monotone" dataKey="revenue" stroke="#3b82f6" strokeWidth={2.5} fill="url(#colorRevenue)" name="Doanh thu" />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        )}

        {/* Category Distribution */}
        {stats.categoryDistribution.length > 0 && (
          <div className="bg-white rounded-xl shadow-sm p-5 border border-gray-100">
            <h2 className="text-base font-semibold text-gray-700 mb-4">📂 Phân bố sản phẩm</h2>
            <ResponsiveContainer width="100%" height={280}>
              <PieChart>
                <Pie
                  data={stats.categoryDistribution}
                  cx="50%" cy="50%"
                  labelLine={false}
                  label={(props: any) => `${props.name ?? ''} (${((props.percent ?? 0) * 100).toFixed(0)}%)`}
                  outerRadius={95} innerRadius={45}
                  fill="#8884d8" dataKey="value" paddingAngle={2}
                >
                  {stats.categoryDistribution.map((_entry, index) => (
                    <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                  ))}
                </Pie>
                <Tooltip />
              </PieChart>
            </ResponsiveContainer>
          </div>
        )}
      </div>

      {/* Row 2: Order Status + Expiring */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-6">
        {/* Order Status */}
        {stats.orderStatusDistribution.length > 0 && (
          <div className="bg-white rounded-xl shadow-sm p-5 border border-gray-100">
            <h2 className="text-base font-semibold text-gray-700 mb-4">🛒 Trạng thái đơn hàng</h2>
            <ResponsiveContainer width="100%" height={280}>
              <BarChart data={stats.orderStatusDistribution}>
                <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
                <XAxis dataKey="name" tick={{ fontSize: 11 }} />
                <YAxis allowDecimals={false} tick={{ fontSize: 11 }} />
                <Tooltip />
                <Bar dataKey="value" radius={[6, 6, 0, 0]} name="Số đơn">
                  {stats.orderStatusDistribution.map((_entry, index) => (
                    <Cell key={`bar-${index}`} fill={COLORS[index % COLORS.length]} />
                  ))}
                </Bar>
              </BarChart>
            </ResponsiveContainer>
          </div>
        )}

        {/* Expiring Products */}
        <div className="bg-white rounded-xl shadow-sm p-5 border border-gray-100">
          <h2 className="text-base font-semibold text-gray-700 mb-4">⏰ Sản phẩm sắp hết hạn</h2>
          {stats.expiringProducts.length === 0 ? (
            <div className="text-center py-8 text-gray-400">
              <div className="text-4xl mb-2">✅</div>
              <p className="text-sm">Không có sản phẩm nào sắp hết hạn</p>
            </div>
          ) : (
            <div className="space-y-3">
              {stats.expiringProducts.map((p: any, i: number) => (
                <div key={i} className="flex items-center justify-between p-3 bg-orange-50 rounded-lg border border-orange-100">
                  <div>
                    <p className="text-sm font-medium text-gray-800">{p.productName || p.name}</p>
                    <p className="text-xs text-gray-500">Lô: {p.lotNumber || p.lotId} • SL: {p.quantity || p.remainingQty}</p>
                  </div>
                  <div className="text-right">
                    <p className="text-xs font-medium text-orange-600">
                      {p.expiryDate ? new Date(p.expiryDate).toLocaleDateString('vi-VN') : 'N/A'}
                    </p>
                    <p className="text-xs text-gray-400">{p.daysUntilExpiry || '?'} ngày</p>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>

      {/* Recent Orders */}
      {stats.recentOrders.length > 0 && (
        <div className="bg-white rounded-xl shadow-sm p-5 border border-gray-100">
          <h2 className="text-base font-semibold text-gray-700 mb-4">🛒 Đơn hàng gần đây</h2>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="border-b border-gray-200">
                  <th className="text-left py-2 px-3 text-xs font-semibold text-gray-500 uppercase">Mã</th>
                  <th className="text-left py-2 px-3 text-xs font-semibold text-gray-500 uppercase">Khách hàng</th>
                  <th className="text-center py-2 px-3 text-xs font-semibold text-gray-500 uppercase">Loại</th>
                  <th className="text-right py-2 px-3 text-xs font-semibold text-gray-500 uppercase">Tổng tiền</th>
                  <th className="text-center py-2 px-3 text-xs font-semibold text-gray-500 uppercase">Trạng thái</th>
                  <th className="text-right py-2 px-3 text-xs font-semibold text-gray-500 uppercase">Thời gian</th>
                </tr>
              </thead>
              <tbody>
                {stats.recentOrders.map((o: any) => (
                  <tr key={o.orderId} className="border-b border-gray-50 hover:bg-gray-50">
                    <td className="py-2.5 px-3 text-sm font-mono font-medium text-blue-600">#{o.orderId}</td>
                    <td className="py-2.5 px-3 text-sm text-gray-700">{o.customerName || `KH #${o.customerId}`}</td>
                    <td className="py-2.5 px-3 text-center">
                      <span className={`text-xs px-2 py-0.5 rounded-full ${o.orderType === 'ONLINE' ? 'bg-blue-100 text-blue-700' : 'bg-gray-100 text-gray-600'}`}>
                        {o.orderType === 'ONLINE' ? '🚚 Online' : '🏪 Offline'}
                      </span>
                    </td>
                    <td className="py-2.5 px-3 text-sm text-right font-medium text-green-600">{formatCurrency(o.totalAmount)}</td>
                    <td className="py-2.5 px-3 text-center">
                      <span className={`px-2 py-1 rounded-full text-xs font-medium ${
                        o.status === 'COMPLETED' ? 'bg-green-100 text-green-700' :
                        o.status === 'CANCELLED' ? 'bg-red-100 text-red-700' :
                        o.status === 'PENDING' ? 'bg-yellow-100 text-yellow-700' :
                        'bg-blue-100 text-blue-700'
                      }`}>
                        {o.status}
                      </span>
                    </td>
                    <td className="py-2.5 px-3 text-xs text-gray-400 text-right">
                      {o.createdAt ? new Date(o.createdAt).toLocaleString('vi-VN', { day: '2-digit', month: '2-digit', hour: '2-digit', minute: '2-digit' }) : ''}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
