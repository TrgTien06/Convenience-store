import { useState } from 'react';
import {
  HiOutlineEye, HiOutlineCode, HiOutlineCog, HiOutlineCube,
  HiOutlineRefresh, HiOutlineSearch, HiOutlinePlay, HiOutlineChartBar,
  HiOutlineStar, HiOutlineUserGroup, HiOutlineTruck, HiOutlineLightningBolt,
  HiOutlineClipboardCheck, HiOutlineDatabase
} from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import { formatCurrency, formatDate } from '../../utils/format';

// ==================== TAB: VIEWS ====================
function ViewsTab() {
  const [activeView, setActiveView] = useState<string>('');
  const [data, setData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [storeIdFilter, setStoreIdFilter] = useState('');

  const views = [
    { key: 'product-overview', label: 'V_PRODUCT_OVERVIEW', desc: 'Tổng quan sản phẩm + danh mục + tồn kho', icon: HiOutlineCube, color: 'bg-blue-500' },
    { key: 'customer-stats', label: 'V_CUSTOMER_ORDER_STATS', desc: 'Thống kê đơn hàng theo khách hàng', icon: HiOutlineUserGroup, color: 'bg-purple-500' },
    { key: 'store-revenue', label: 'V_STORE_REVENUE_RANKING', desc: 'Xếp hạng doanh thu cửa hàng (ROWNUM)', icon: HiOutlineChartBar, color: 'bg-emerald-500' },
    { key: 'expiring', label: 'V_EXPIRING_PRODUCTS', desc: 'Sản phẩm sắp hết hạn', icon: HiOutlineTruck, color: 'bg-amber-500' },
  ];

  const fetchView = async (key: string) => {
    setLoading(true);
    setActiveView(key);
    setData([]);
    try {
      let url = '';
      if (key === 'product-overview') url = '/Dashboard/products/overview';
      else if (key === 'customer-stats') url = '/Dashboard/customers/stats';
      else if (key === 'store-revenue') url = '/Dashboard/stores/revenue';
      else if (key === 'expiring') {
        url = '/Dashboard/products/expiring';
        if (storeIdFilter) url += `?storeId=${storeIdFilter}`;
      }
      const res = await axiosClient.get(url);
      const items = res.data?.data || res.data || [];
      setData(Array.isArray(items) ? items : []);
      toast.success(`✅ Đã gọi VIEW thành công! (${(Array.isArray(items) ? items : []).length} dòng)`);
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi gọi View');
    } finally {
      setLoading(false);
    }
  };

  const renderTable = () => {
    if (data.length === 0) return <p className="text-gray-400 text-center py-8">Chưa có dữ liệu. Nhấn nút để gọi View.</p>;

    const columns = Object.keys(data[0]);
    return (
      <div className="overflow-x-auto">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b-2 border-gray-200">
              {columns.map(col => (
                <th key={col} className="text-left py-3 px-3 font-semibold text-gray-600 whitespace-nowrap bg-gray-50">{col}</th>
              ))}
            </tr>
          </thead>
          <tbody>
            {data.map((row, i) => (
              <tr key={i} className="border-b border-gray-100 hover:bg-blue-50/30 transition-colors">
                {columns.map(col => (
                  <td key={col} className="py-2.5 px-3 text-gray-700 whitespace-nowrap">
                    {typeof row[col] === 'number' && col.toLowerCase().includes('price') || col.toLowerCase().includes('revenue') || col.toLowerCase().includes('spent') || col.toLowerCase().includes('profit') || col.toLowerCase().includes('discount') || col.toLowerCase().includes('value')
                      ? formatCurrency(row[col])
                      : String(row[col] ?? '')}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    );
  };

  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {views.map(v => (
          <button
            key={v.key}
            onClick={() => fetchView(v.key)}
            disabled={loading}
            className={`flex items-start gap-4 p-5 rounded-xl border-2 transition-all text-left hover:shadow-lg hover:-translate-y-0.5 ${activeView === v.key ? 'border-blue-500 bg-blue-50 shadow-md' : 'border-gray-200 bg-white hover:border-blue-300'}`}
          >
            <div className={`${v.color} p-3 rounded-xl text-white shrink-0`}>
              <v.icon size={24} />
            </div>
            <div className="min-w-0">
              <p className="font-bold text-gray-800 text-sm">{v.label}</p>
              <p className="text-xs text-gray-500 mt-1">{v.desc}</p>
              {v.key === 'store-revenue' && <span className="inline-block mt-1 px-2 py-0.5 bg-emerald-100 text-emerald-700 text-xs rounded-full font-medium">ROWNUM</span>}
            </div>
          </button>
        ))}
      </div>

      {activeView === 'expiring' && (
        <div className="flex items-center gap-3 p-4 bg-amber-50 rounded-xl border border-amber-200">
          <label className="text-sm font-medium text-amber-800">Store ID (tùy chọn):</label>
          <input
            type="number"
            value={storeIdFilter}
            onChange={(e) => setStoreIdFilter(e.target.value)}
            placeholder="Để trống = tất cả"
            className="input-field w-40"
          />
          <button onClick={() => fetchView('expiring')} className="btn-primary text-sm" disabled={loading}>
            <HiOutlineRefresh className={`inline mr-1 ${loading ? 'animate-spin' : ''}`} size={16} /> Tải lại
          </button>
        </div>
      )}

      {/* Data Result */}
      <div className="card">
        <div className="flex items-center justify-between mb-4">
          <h3 className="font-bold text-gray-700 flex items-center gap-2">
            <HiOutlineDatabase size={20} className="text-blue-500" />
            Kết quả ({data.length} dòng)
          </h3>
          {activeView && (
            <span className="px-3 py-1 bg-blue-100 text-blue-700 text-xs rounded-full font-semibold">
              {views.find(v => v.key === activeView)?.label}
            </span>
          )}
        </div>
        {loading ? (
          <div className="flex items-center justify-center py-12">
            <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full"></div>
            <span className="ml-3 text-gray-500">Đang gọi Oracle View...</span>
          </div>
        ) : renderTable()}
      </div>
    </div>
  );
}

// ==================== TAB: FUNCTIONS ====================
function FunctionsTab() {
  // State for each function
  const [revenueForm, setRevenueForm] = useState({ storeId: '1', fromDate: '2025-01-01', toDate: '2026-12-31' });
  const [revenueResult, setRevenueResult] = useState<number | null>(null);
  const [loyaltyForm, setLoyaltyForm] = useState({ amount: '150000' });
  const [loyaltyResult, setLoyaltyResult] = useState<number | null>(null);
  const [stockForm, setStockForm] = useState({ productId: '1', storeId: '1', quantity: '5' });
  const [stockResult, setStockResult] = useState<string | null>(null);
  const [orderCodeForm, setOrderCodeForm] = useState({ storeId: '1' });
  const [orderCodeResult, setOrderCodeResult] = useState<string | null>(null);
  const [loading, setLoading] = useState('');

  const callGetRevenue = async () => {
    setLoading('revenue');
    try {
      const res = await axiosClient.get('/Dashboard/revenue', {
        params: { storeId: revenueForm.storeId, fromDate: revenueForm.fromDate, toDate: revenueForm.toDate }
      });
      setRevenueResult(res.data?.data ?? res.data);
      toast.success('✅ FN_GET_REVENUE thực thi thành công!');
    } catch (err: any) { toast.error(err.response?.data?.message || 'Lỗi!'); }
    finally { setLoading(''); }
  };

  const callLoyaltyPoints = async () => {
    setLoading('loyalty');
    try {
      const res = await axiosClient.get('/Dashboard/loyalty-points', { params: { totalAmount: loyaltyForm.amount } });
      setLoyaltyResult(res.data?.data ?? res.data);
      toast.success('✅ FN_CALCULATE_LOYALTY_POINTS thực thi thành công!');
    } catch (err: any) { toast.error(err.response?.data?.message || 'Lỗi!'); }
    finally { setLoading(''); }
  };

  const callCheckStock = async () => {
    setLoading('stock');
    try {
      const res = await axiosClient.get('/Dashboard/check-stock', {
        params: { productId: stockForm.productId, storeId: stockForm.storeId, quantity: stockForm.quantity }
      });
      setStockResult(res.data?.data ?? res.data);
      toast.success('✅ FN_CHECK_STOCK thực thi thành công!');
    } catch (err: any) { toast.error(err.response?.data?.message || 'Lỗi!'); }
    finally { setLoading(''); }
  };

  const callGenerateOrderCode = async () => {
    setLoading('ordercode');
    try {
      const res = await axiosClient.get('/Dashboard/generate-order-code', { params: { storeId: orderCodeForm.storeId } });
      setOrderCodeResult(res.data?.data ?? res.data);
      toast.success('✅ FN_GENERATE_ORDER_CODE thực thi thành công! (dùng SEQUENCE)');
    } catch (err: any) { toast.error(err.response?.data?.message || 'Lỗi!'); }
    finally { setLoading(''); }
  };

  return (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      {/* FN_GET_REVENUE */}
      <div className="card border-2 border-blue-100 hover:border-blue-300 transition-colors">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-blue-500 p-2.5 rounded-xl text-white"><HiOutlineChartBar size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">FN_GET_REVENUE</h3>
            <p className="text-xs text-gray-500">Tính tổng doanh thu theo khoảng thời gian</p>
          </div>
        </div>
        <div className="space-y-3">
          <div>
            <label className="text-xs font-medium text-gray-600">Store ID</label>
            <input type="number" value={revenueForm.storeId} onChange={e => setRevenueForm({ ...revenueForm, storeId: e.target.value })} className="input-field" />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="text-xs font-medium text-gray-600">Từ ngày</label>
              <input type="date" value={revenueForm.fromDate} onChange={e => setRevenueForm({ ...revenueForm, fromDate: e.target.value })} className="input-field" />
            </div>
            <div>
              <label className="text-xs font-medium text-gray-600">Đến ngày</label>
              <input type="date" value={revenueForm.toDate} onChange={e => setRevenueForm({ ...revenueForm, toDate: e.target.value })} className="input-field" />
            </div>
          </div>
          <button onClick={callGetRevenue} disabled={loading === 'revenue'} className="btn-primary w-full flex items-center justify-center gap-2">
            {loading === 'revenue' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi Function
          </button>
          {revenueResult !== null && (
            <div className="mt-3 p-4 bg-blue-50 rounded-xl border border-blue-200 text-center">
              <p className="text-xs text-blue-600 font-medium">KẾT QUẢ</p>
              <p className="text-2xl font-bold text-blue-700">{formatCurrency(revenueResult)}</p>
            </div>
          )}
        </div>
      </div>

      {/* FN_CALCULATE_LOYALTY_POINTS */}
      <div className="card border-2 border-purple-100 hover:border-purple-300 transition-colors">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-purple-500 p-2.5 rounded-xl text-white"><HiOutlineStar size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">FN_CALCULATE_LOYALTY_POINTS</h3>
            <p className="text-xs text-gray-500">Tính điểm loyalty cho đơn hàng</p>
          </div>
        </div>
        <div className="space-y-3">
          <div>
            <label className="text-xs font-medium text-gray-600">Tổng tiền đơn hàng (VNĐ)</label>
            <input type="number" value={loyaltyForm.amount} onChange={e => setLoyaltyForm({ amount: e.target.value })} className="input-field" placeholder="VD: 500000" />
          </div>
          <button onClick={callLoyaltyPoints} disabled={loading === 'loyalty'} className="btn-primary w-full flex items-center justify-center gap-2" style={{ backgroundColor: '#8b5cf6' }}>
            {loading === 'loyalty' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi Function
          </button>
          {loyaltyResult !== null && (
            <div className="mt-3 p-4 bg-purple-50 rounded-xl border border-purple-200 text-center">
              <p className="text-xs text-purple-600 font-medium">KẾT QUẢ</p>
              <p className="text-2xl font-bold text-purple-700">🎯 {loyaltyResult} điểm</p>
            </div>
          )}
        </div>
      </div>

      {/* FN_CHECK_STOCK */}
      <div className="card border-2 border-emerald-100 hover:border-emerald-300 transition-colors">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-emerald-500 p-2.5 rounded-xl text-white"><HiOutlineSearch size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">FN_CHECK_STOCK</h3>
            <p className="text-xs text-gray-500">Kiểm tra tồn kho sản phẩm</p>
          </div>
        </div>
        <div className="space-y-3">
          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="text-xs font-medium text-gray-600">Product ID</label>
              <input type="number" value={stockForm.productId} onChange={e => setStockForm({ ...stockForm, productId: e.target.value })} className="input-field" />
            </div>
            <div>
              <label className="text-xs font-medium text-gray-600">Store ID</label>
              <input type="number" value={stockForm.storeId} onChange={e => setStockForm({ ...stockForm, storeId: e.target.value })} className="input-field" />
            </div>
            <div>
              <label className="text-xs font-medium text-gray-600">Số lượng</label>
              <input type="number" value={stockForm.quantity} onChange={e => setStockForm({ ...stockForm, quantity: e.target.value })} className="input-field" />
            </div>
          </div>
          <button onClick={callCheckStock} disabled={loading === 'stock'} className="btn-primary w-full flex items-center justify-center gap-2" style={{ backgroundColor: '#10b981' }}>
            {loading === 'stock' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi Function
          </button>
          {stockResult !== null && (
            <div className={`mt-3 p-4 rounded-xl border text-center ${stockResult === 'Y' ? 'bg-emerald-50 border-emerald-200' : 'bg-red-50 border-red-200'}`}>
              <p className={`text-xs font-medium ${stockResult === 'Y' ? 'text-emerald-600' : 'text-red-600'}`}>KẾT QUẢ</p>
              <p className={`text-2xl font-bold ${stockResult === 'Y' ? 'text-emerald-700' : 'text-red-700'}`}>
                {stockResult === 'Y' ? '✅ Còn hàng' : '❌ Hết hàng'}
              </p>
            </div>
          )}
        </div>
      </div>

      {/* FN_GENERATE_ORDER_CODE */}
      <div className="card border-2 border-amber-100 hover:border-amber-300 transition-colors">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-amber-500 p-2.5 rounded-xl text-white"><HiOutlineClipboardCheck size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">FN_GENERATE_ORDER_CODE</h3>
            <p className="text-xs text-gray-500">Tạo mã đơn hàng tự động</p>
            <span className="inline-block mt-1 px-2 py-0.5 bg-amber-100 text-amber-700 text-xs rounded-full font-medium">SEQUENCE</span>
          </div>
        </div>
        <div className="space-y-3">
          <div>
            <label className="text-xs font-medium text-gray-600">Store ID</label>
            <input type="number" value={orderCodeForm.storeId} onChange={e => setOrderCodeForm({ storeId: e.target.value })} className="input-field" />
          </div>
          <button onClick={callGenerateOrderCode} disabled={loading === 'ordercode'} className="btn-primary w-full flex items-center justify-center gap-2" style={{ backgroundColor: '#f59e0b' }}>
            {loading === 'ordercode' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi Function
          </button>
          {orderCodeResult !== null && (
            <div className="mt-3 p-4 bg-amber-50 rounded-xl border border-amber-200 text-center">
              <p className="text-xs text-amber-600 font-medium">MÃ ĐƠN HÀNG (từ SEQ_ORDER_CODE)</p>
              <p className="text-2xl font-bold text-amber-700 font-mono">{orderCodeResult}</p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

// ==================== TAB: PROCEDURES ====================
function ProceduresTab() {
  const [placeOrderForm, setPlaceOrderForm] = useState({ orderId: '' });
  const [placeOrderResult, setPlaceOrderResult] = useState<string | null>(null);
  const [flashSaleForm, setFlashSaleForm] = useState({ daysBefore: '3', discountPct: '30' });
  const [flashSaleResult, setFlashSaleResult] = useState<string | null>(null);
  const [returnForm, setReturnForm] = useState({ returnId: '', staffId: '1', resolution: 'REFUND' });
  const [returnResult, setReturnResult] = useState<string | null>(null);
  const [loading, setLoading] = useState('');

  const callPlaceOrder = async () => {
    if (!placeOrderForm.orderId) { toast.error('Vui lòng nhập Order ID!'); return; }
    setLoading('place');
    try {
      const res = await axiosClient.post(`/Dashboard/orders/${placeOrderForm.orderId}/place`);
      setPlaceOrderResult(res.data?.data || res.data?.message || JSON.stringify(res.data));
      toast.success('✅ SP_PLACE_ORDER thực thi thành công!');
    } catch (err: any) {
      const msg = err.response?.data?.data || err.response?.data?.message || 'Lỗi khi gọi Procedure';
      setPlaceOrderResult(msg);
      toast.error(msg);
    } finally { setLoading(''); }
  };

  const callAutoFlashSale = async () => {
    setLoading('flash');
    try {
      const res = await axiosClient.post(`/Dashboard/flash-sales/auto-expiry?daysBefore=${flashSaleForm.daysBefore}&discountPct=${flashSaleForm.discountPct}`);
      const count = res.data?.data ?? res.data;
      setFlashSaleResult(`Đã tạo ${count} Flash Sale tự động (dùng SEQ_PROMOTION_CODE)`);
      toast.success('✅ SP_AUTO_FLASH_SALE_EXPIRY thực thi thành công!');
    } catch (err: any) {
      const msg = err.response?.data?.message || 'Lỗi!';
      setFlashSaleResult(msg);
      toast.error(msg);
    } finally { setLoading(''); }
  };

  const callProcessReturn = async () => {
    if (!returnForm.returnId) { toast.error('Vui lòng nhập Return ID!'); return; }
    setLoading('return');
    try {
      const res = await axiosClient.post(
        `/Dashboard/returns/${returnForm.returnId}/process?staffId=${returnForm.staffId}&resolution=${returnForm.resolution}`
      );
      setReturnResult(res.data?.data || res.data?.message || JSON.stringify(res.data));
      toast.success('✅ SP_PROCESS_RETURN thực thi thành công!');
    } catch (err: any) {
      const msg = err.response?.data?.data || err.response?.data?.message || 'Lỗi!';
      setReturnResult(msg);
      toast.error(msg);
    } finally { setLoading(''); }
  };

  return (
    <div className="space-y-6">
      {/* SP_PLACE_ORDER */}
      <div className="card border-l-4 border-blue-500">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-blue-500 p-2.5 rounded-xl text-white"><HiOutlineCog size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">SP_PLACE_ORDER</h3>
            <p className="text-xs text-gray-500">Đặt hàng: trừ tồn kho + cộng loyalty points + cập nhật trạng thái</p>
          </div>
        </div>
        <div className="flex items-end gap-4">
          <div className="flex-1">
            <label className="text-xs font-medium text-gray-600">Order ID</label>
            <input
              type="number"
              value={placeOrderForm.orderId}
              onChange={e => setPlaceOrderForm({ orderId: e.target.value })}
              className="input-field"
              placeholder="Nhập ID đơn hàng"
            />
          </div>
          <button onClick={callPlaceOrder} disabled={loading === 'place'} className="btn-primary flex items-center gap-2 h-[42px]">
            {loading === 'place' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi Procedure
          </button>
        </div>
        {placeOrderResult && (
          <div className={`mt-4 p-4 rounded-xl border ${placeOrderResult.includes('THANH_CONG') ? 'bg-emerald-50 border-emerald-200 text-emerald-700' : 'bg-red-50 border-red-200 text-red-700'}`}>
            <p className="text-xs font-medium mb-1">KẾT QUẢ SP_PLACE_ORDER:</p>
            <p className="font-semibold">{placeOrderResult}</p>
          </div>
        )}
      </div>

      {/* SP_AUTO_FLASH_SALE_EXPIRY */}
      <div className="card border-l-4 border-purple-500">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-purple-500 p-2.5 rounded-xl text-white"><HiOutlineLightningBolt size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">SP_AUTO_FLASH_SALE_EXPIRY</h3>
            <p className="text-xs text-gray-500">Tự động tạo Flash Sale cho sản phẩm sắp hết hạn</p>
            <span className="inline-block mt-1 px-2 py-0.5 bg-purple-100 text-purple-700 text-xs rounded-full font-medium">SEQUENCE (SEQ_PROMOTION_CODE)</span>
          </div>
        </div>
        <div className="flex items-end gap-4">
          <div className="w-48">
            <label className="text-xs font-medium text-gray-600">Số ngày trước hết hạn</label>
            <input
              type="number"
              value={flashSaleForm.daysBefore}
              onChange={e => setFlashSaleForm({ ...flashSaleForm, daysBefore: e.target.value })}
              className="input-field"
            />
          </div>
          <div className="w-48">
            <label className="text-xs font-medium text-gray-600">% Giảm giá</label>
            <input
              type="number"
              value={flashSaleForm.discountPct}
              onChange={e => setFlashSaleForm({ ...flashSaleForm, discountPct: e.target.value })}
              className="input-field"
              min="1" max="90"
            />
          </div>
          <button onClick={callAutoFlashSale} disabled={loading === 'flash'} className="btn-primary flex items-center gap-2 h-[42px]" style={{ backgroundColor: '#8b5cf6' }}>
            {loading === 'flash' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi Procedure
          </button>
        </div>
        {flashSaleResult && (
          <div className="mt-4 p-4 rounded-xl bg-purple-50 border border-purple-200 text-purple-700">
            <p className="text-xs font-medium mb-1">KẾT QUẢ SP_AUTO_FLASH_SALE_EXPIRY:</p>
            <p className="font-semibold">{flashSaleResult}</p>
          </div>
        )}
      </div>

      {/* SP_PROCESS_RETURN */}
      <div className="card border-l-4 border-amber-500">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-amber-500 p-2.5 rounded-xl text-white"><HiOutlineClipboardCheck size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">SP_PROCESS_RETURN</h3>
            <p className="text-xs text-gray-500">Xử lý trả hàng: hoàn tiền + hoàn tồn kho</p>
          </div>
        </div>
        <div className="flex items-end gap-4 flex-wrap">
          <div className="w-36">
            <label className="text-xs font-medium text-gray-600">Return ID</label>
            <input
              type="number"
              value={returnForm.returnId}
              onChange={e => setReturnForm({ ...returnForm, returnId: e.target.value })}
              className="input-field"
              placeholder="ID"
            />
          </div>
          <div className="w-36">
            <label className="text-xs font-medium text-gray-600">Staff ID</label>
            <input
              type="number"
              value={returnForm.staffId}
              onChange={e => setReturnForm({ ...returnForm, staffId: e.target.value })}
              className="input-field"
            />
          </div>
          <div className="w-48">
            <label className="text-xs font-medium text-gray-600">Hướng xử lý</label>
            <select
              value={returnForm.resolution}
              onChange={e => setReturnForm({ ...returnForm, resolution: e.target.value })}
              className="input-field"
            >
              <option value="REFUND">Hoàn tiền</option>
              <option value="EXCHANGE">Đổi hàng</option>
              <option value="REJECT">Từ chối</option>
            </select>
          </div>
          <button onClick={callProcessReturn} disabled={loading === 'return'} className="btn-primary flex items-center gap-2 h-[42px]" style={{ backgroundColor: '#f59e0b' }}>
            {loading === 'return' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi Procedure
          </button>
        </div>
        {returnResult && (
          <div className={`mt-4 p-4 rounded-xl border ${returnResult.includes('THANH_CONG') ? 'bg-emerald-50 border-emerald-200 text-emerald-700' : 'bg-red-50 border-red-200 text-red-700'}`}>
            <p className="text-xs font-medium mb-1">KẾT QUẢ SP_PROCESS_RETURN:</p>
            <p className="font-semibold">{returnResult}</p>
          </div>
        )}
      </div>

      {/* Info box about Triggers */}
      <div className="card bg-gradient-to-r from-gray-50 to-blue-50 border-2 border-dashed border-blue-200">
        <h3 className="font-bold text-gray-700 flex items-center gap-2 mb-3">
          ⚡ Triggers (Tự động kích hoạt)
        </h3>
        <p className="text-sm text-gray-600 mb-3">Các Trigger được kích hoạt tự động khi thực hiện các thao tác trên giao diện:</p>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <div className="p-3 bg-white rounded-lg border border-gray-200">
            <p className="font-semibold text-sm text-gray-800">TRG_LOW_STOCK_WARNING</p>
            <p className="text-xs text-gray-500">→ Kích hoạt khi tồn kho giảm xuống dưới ngưỡng (qua SP_PLACE_ORDER)</p>
          </div>
          <div className="p-3 bg-white rounded-lg border border-gray-200">
            <p className="font-semibold text-sm text-gray-800">TRG_INVENTORY_TIMESTAMP</p>
            <p className="text-xs text-gray-500">→ Kích hoạt khi cập nhật tồn kho (tự động set LAST_UPDATED)</p>
          </div>
          <div className="p-3 bg-white rounded-lg border border-gray-200">
            <p className="font-semibold text-sm text-gray-800">TRG_PREVENT_DELETE_COMPLETED_ORDER</p>
            <p className="text-xs text-gray-500">→ Ngăn chặn xóa đơn hàng đã hoàn thành</p>
          </div>
          <div className="p-3 bg-white rounded-lg border border-gray-200">
            <p className="font-semibold text-sm text-gray-800">TRG_AUTO_QR_CODE</p>
            <p className="text-xs text-gray-500">→ Tự động tạo QR Code khi tạo đơn hàng mới (dùng SEQ_ORDER_CODE)</p>
          </div>
        </div>
      </div>
    </div>
  );
}

// ==================== TAB: PACKAGE ====================
function PackageTab() {
  const [summaryForm, setSummaryForm] = useState({ storeId: '1', fromDate: '2025-01-01', toDate: '2026-12-31' });
  const [summaryResult, setSummaryResult] = useState<any>(null);
  const [topProductsForm, setTopProductsForm] = useState({ storeId: '1', topN: '5' });
  const [topProductsResult, setTopProductsResult] = useState<any[]>([]);
  const [tiersResult, setTiersResult] = useState<string | null>(null);
  const [loading, setLoading] = useState('');

  const callSummaryReport = async () => {
    setLoading('summary');
    try {
      const res = await axiosClient.get(`/Dashboard/stores/${summaryForm.storeId}/summary`, {
        params: { fromDate: summaryForm.fromDate, toDate: summaryForm.toDate }
      });
      setSummaryResult(res.data?.data ?? res.data);
      toast.success('✅ PKG_STORE_MANAGEMENT.GENERATE_SUMMARY_REPORT thực thi thành công!');
    } catch (err: any) { toast.error(err.response?.data?.message || 'Lỗi!'); }
    finally { setLoading(''); }
  };

  const callTopProducts = async () => {
    setLoading('top');
    try {
      const res = await axiosClient.get(`/Dashboard/stores/${topProductsForm.storeId}/top-products`, {
        params: { topN: topProductsForm.topN }
      });
      const items = res.data?.data || res.data || [];
      setTopProductsResult(Array.isArray(items) ? items : []);
      toast.success('✅ PKG_STORE_MANAGEMENT.GET_TOP_PRODUCTS thực thi thành công! (ROWNUM)');
    } catch (err: any) { toast.error(err.response?.data?.message || 'Lỗi!'); }
    finally { setLoading(''); }
  };

  const callUpdateTiers = async () => {
    setLoading('tiers');
    try {
      const res = await axiosClient.post('/Dashboard/customers/update-tiers');
      setTiersResult(res.data?.data || res.data?.message || 'Cập nhật thành công');
      toast.success('✅ PKG_STORE_MANAGEMENT.UPDATE_CUSTOMER_TIERS thực thi thành công!');
    } catch (err: any) { toast.error(err.response?.data?.message || 'Lỗi!'); }
    finally { setLoading(''); }
  };

  return (
    <div className="space-y-6">
      {/* Package header */}
      <div className="p-5 bg-gradient-to-r from-indigo-500 to-purple-600 rounded-2xl text-white">
        <h3 className="text-xl font-bold flex items-center gap-2">
          📦 PKG_STORE_MANAGEMENT
        </h3>
        <p className="text-indigo-100 text-sm mt-1">Package chứa: 2 Functions (get_revenue, get_top_products) + 2 Procedures (generate_summary_report, update_customer_tiers)</p>
      </div>

      {/* GENERATE_SUMMARY_REPORT */}
      <div className="card border-l-4 border-indigo-500">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-indigo-500 p-2.5 rounded-xl text-white"><HiOutlineChartBar size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">PKG_STORE_MANAGEMENT.GENERATE_SUMMARY_REPORT</h3>
            <p className="text-xs text-gray-500">Báo cáo tổng hợp cửa hàng (Procedure trong Package)</p>
          </div>
        </div>
        <div className="flex items-end gap-4 flex-wrap">
          <div className="w-32">
            <label className="text-xs font-medium text-gray-600">Store ID</label>
            <input type="number" value={summaryForm.storeId} onChange={e => setSummaryForm({ ...summaryForm, storeId: e.target.value })} className="input-field" />
          </div>
          <div className="w-44">
            <label className="text-xs font-medium text-gray-600">Từ ngày</label>
            <input type="date" value={summaryForm.fromDate} onChange={e => setSummaryForm({ ...summaryForm, fromDate: e.target.value })} className="input-field" />
          </div>
          <div className="w-44">
            <label className="text-xs font-medium text-gray-600">Đến ngày</label>
            <input type="date" value={summaryForm.toDate} onChange={e => setSummaryForm({ ...summaryForm, toDate: e.target.value })} className="input-field" />
          </div>
          <button onClick={callSummaryReport} disabled={loading === 'summary'} className="btn-primary flex items-center gap-2 h-[42px]" style={{ backgroundColor: '#6366f1' }}>
            {loading === 'summary' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi
          </button>
        </div>
        {summaryResult && (
          <div className="mt-4 grid grid-cols-2 md:grid-cols-4 gap-4">
            <div className="p-4 bg-indigo-50 rounded-xl text-center border border-indigo-200">
              <p className="text-xs text-indigo-600 font-medium">Tổng doanh thu</p>
              <p className="text-lg font-bold text-indigo-700">{formatCurrency(summaryResult.totalRevenue || 0)}</p>
            </div>
            <div className="p-4 bg-blue-50 rounded-xl text-center border border-blue-200">
              <p className="text-xs text-blue-600 font-medium">Tổng đơn hàng</p>
              <p className="text-lg font-bold text-blue-700">{summaryResult.totalOrders || 0}</p>
            </div>
            <div className="p-4 bg-purple-50 rounded-xl text-center border border-purple-200">
              <p className="text-xs text-purple-600 font-medium">Tổng khách hàng</p>
              <p className="text-lg font-bold text-purple-700">{summaryResult.totalCustomers || 0}</p>
            </div>
            <div className="p-4 bg-emerald-50 rounded-xl text-center border border-emerald-200">
              <p className="text-xs text-emerald-600 font-medium">Giá trị TB/đơn</p>
              <p className="text-lg font-bold text-emerald-700">{formatCurrency(summaryResult.avgOrderValue || 0)}</p>
            </div>
          </div>
        )}
      </div>

      {/* GET_TOP_PRODUCTS */}
      <div className="card border-l-4 border-pink-500">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-pink-500 p-2.5 rounded-xl text-white"><HiOutlineStar size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">PKG_STORE_MANAGEMENT.GET_TOP_PRODUCTS</h3>
            <p className="text-xs text-gray-500">Top sản phẩm bán chạy (Function trả SYS_REFCURSOR trong Package)</p>
            <span className="inline-block mt-1 px-2 py-0.5 bg-pink-100 text-pink-700 text-xs rounded-full font-medium">ROWNUM</span>
          </div>
        </div>
        <div className="flex items-end gap-4">
          <div className="w-32">
            <label className="text-xs font-medium text-gray-600">Store ID</label>
            <input type="number" value={topProductsForm.storeId} onChange={e => setTopProductsForm({ ...topProductsForm, storeId: e.target.value })} className="input-field" />
          </div>
          <div className="w-32">
            <label className="text-xs font-medium text-gray-600">Top N</label>
            <input type="number" value={topProductsForm.topN} onChange={e => setTopProductsForm({ ...topProductsForm, topN: e.target.value })} className="input-field" min="1" max="20" />
          </div>
          <button onClick={callTopProducts} disabled={loading === 'top'} className="btn-primary flex items-center gap-2 h-[42px]" style={{ backgroundColor: '#ec4899' }}>
            {loading === 'top' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Thực thi
          </button>
        </div>
        {topProductsResult.length > 0 && (
          <div className="mt-4 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b-2 border-gray-200 bg-gray-50">
                  <th className="text-left py-3 px-3 font-semibold text-gray-600">Hạng (ROWNUM)</th>
                  <th className="text-left py-3 px-3 font-semibold text-gray-600">Sản phẩm</th>
                  <th className="text-right py-3 px-3 font-semibold text-gray-600">Đã bán</th>
                  <th className="text-right py-3 px-3 font-semibold text-gray-600">Doanh thu</th>
                </tr>
              </thead>
              <tbody>
                {topProductsResult.map((p, i) => (
                  <tr key={i} className="border-b border-gray-100 hover:bg-pink-50/30">
                    <td className="py-2.5 px-3">
                      <span className={`inline-flex items-center justify-center w-7 h-7 rounded-full text-xs font-bold ${i === 0 ? 'bg-yellow-400 text-white' : i === 1 ? 'bg-gray-300 text-white' : i === 2 ? 'bg-amber-600 text-white' : 'bg-gray-100 text-gray-600'}`}>
                        {p.rankNo || i + 1}
                      </span>
                    </td>
                    <td className="py-2.5 px-3 font-medium text-gray-800">{p.productName}</td>
                    <td className="py-2.5 px-3 text-right text-blue-600 font-medium">{p.totalSold}</td>
                    <td className="py-2.5 px-3 text-right text-emerald-600 font-medium">{formatCurrency(p.totalRevenue)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* UPDATE_CUSTOMER_TIERS */}
      <div className="card border-l-4 border-emerald-500">
        <div className="flex items-center gap-3 mb-4">
          <div className="bg-emerald-500 p-2.5 rounded-xl text-white"><HiOutlineUserGroup size={22} /></div>
          <div>
            <h3 className="font-bold text-gray-800">PKG_STORE_MANAGEMENT.UPDATE_CUSTOMER_TIERS</h3>
            <p className="text-xs text-gray-500">Cập nhật hạng khách hàng (VIP/GOLD/SILVER/BRONZE) - Procedure trong Package</p>
          </div>
        </div>
        <div className="flex items-center gap-4">
          <button onClick={callUpdateTiers} disabled={loading === 'tiers'} className="btn-primary flex items-center gap-2" style={{ backgroundColor: '#10b981' }}>
            {loading === 'tiers' ? <div className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" /> : <HiOutlinePlay size={18} />}
            Cập nhật hạng tất cả khách hàng
          </button>
          {tiersResult && (
            <span className="px-4 py-2 bg-emerald-50 text-emerald-700 rounded-lg border border-emerald-200 text-sm font-medium">
              ✅ {tiersResult}
            </span>
          )}
        </div>
      </div>
    </div>
  );
}

// ==================== MAIN PAGE ====================
const tabs = [
  { key: 'views', label: 'Views', icon: HiOutlineEye, count: 4, color: 'blue' },
  { key: 'functions', label: 'Functions', icon: HiOutlineCode, count: 4, color: 'emerald' },
  { key: 'procedures', label: 'Procedures & Triggers', icon: HiOutlineCog, count: '4+4', color: 'purple' },
  { key: 'package', label: 'Package', icon: HiOutlineCube, count: 1, color: 'indigo' },
];

export default function AdminDatabasePage() {
  const [activeTab, setActiveTab] = useState('views');

  return (
    <div>
      {/* Page Header */}
      <div className="mb-6">
        <h1 className="text-2xl font-bold text-gray-800 flex items-center gap-2">
          <HiOutlineDatabase size={28} className="text-blue-600" />
          Oracle Database Objects
        </h1>
        <p className="text-sm text-gray-500 mt-1">
          Thực thi View, Function, Procedure, Trigger, Sequence, Package trực tiếp từ giao diện
        </p>
      </div>

      {/* Tabs */}
      <div className="flex flex-wrap gap-2 mb-6 p-1 bg-gray-100 rounded-xl">
        {tabs.map(tab => (
          <button
            key={tab.key}
            onClick={() => setActiveTab(tab.key)}
            className={`flex items-center gap-2 px-5 py-2.5 rounded-lg font-medium text-sm transition-all ${activeTab === tab.key
                ? 'bg-white text-gray-800 shadow-sm'
                : 'text-gray-500 hover:text-gray-700 hover:bg-white/50'
              }`}
          >
            <tab.icon size={18} />
            {tab.label}
            <span className={`px-2 py-0.5 rounded-full text-xs font-bold ${activeTab === tab.key ? 'bg-blue-100 text-blue-700' : 'bg-gray-200 text-gray-500'
              }`}>{tab.count}</span>
          </button>
        ))}
      </div>

      {/* Tab Content */}
      {activeTab === 'views' && <ViewsTab />}
      {activeTab === 'functions' && <FunctionsTab />}
      {activeTab === 'procedures' && <ProceduresTab />}
      {activeTab === 'package' && <PackageTab />}
    </div>
  );
}
