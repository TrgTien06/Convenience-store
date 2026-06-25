import { useState, useEffect } from 'react';
import { HiOutlineClipboardList, HiOutlineFilter } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';

interface AuditLog {
  auditLogId: number;
  userType: string;
  userId?: number;
  userName: string;
  action: string;
  entityType: string;
  entityId?: number;
  oldValues?: string;
  newValues?: string;
  ipAddress?: string;
  createdAt: string;
}

const ACTION_COLORS: Record<string, string> = {
  CREATE: 'bg-green-100 text-green-700',
  UPDATE: 'bg-blue-100 text-blue-700',
  DELETE: 'bg-red-100 text-red-700',
  LOGIN: 'bg-purple-100 text-purple-700',
  LOGOUT: 'bg-gray-100 text-gray-600',
};

export default function AdminAuditLogs() {
  const [logs, setLogs] = useState<AuditLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [filters, setFilters] = useState({ action: '', entityType: '', fromDate: '', toDate: '' });

  const fetchLogs = async () => {
    setLoading(true);
    try {
      const params: any = { page, pageSize: 20 };
      if (filters.action) params.action = filters.action;
      if (filters.entityType) params.entityType = filters.entityType;
      if (filters.fromDate) params.fromDate = filters.fromDate;
      if (filters.toDate) params.toDate = filters.toDate;

      const res = await axiosClient.get('/AuditLogs', { params });
      const data = res.data?.data || res.data;
      setLogs(data?.items || []);
      setTotalCount(data?.totalCount || 0);
    } catch { /* ignore */ }
    setLoading(false);
  };

  useEffect(() => { fetchLogs(); }, [page, filters]);

  const totalPages = Math.ceil(totalCount / 20);

  return (
    <div>
      <h1 className="text-2xl font-bold text-gray-800 mb-6">📋 Nhật ký hoạt động</h1>

      {/* Filters */}
      <div className="card mb-6">
        <div className="flex items-center gap-2 mb-3">
          <HiOutlineFilter size={18} className="text-gray-500" />
          <span className="text-sm font-medium text-gray-600">Bộ lọc</span>
        </div>
        <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
          <select value={filters.action} onChange={e => { setFilters({ ...filters, action: e.target.value }); setPage(1); }}
            className="border rounded-lg px-3 py-2 text-sm">
            <option value="">Tất cả hành động</option>
            <option value="CREATE">Tạo mới</option>
            <option value="UPDATE">Cập nhật</option>
            <option value="DELETE">Xóa</option>
            <option value="LOGIN">Đăng nhập</option>
          </select>
          <select value={filters.entityType} onChange={e => { setFilters({ ...filters, entityType: e.target.value }); setPage(1); }}
            className="border rounded-lg px-3 py-2 text-sm">
            <option value="">Tất cả đối tượng</option>
            <option value="ORDER">Đơn hàng</option>
            <option value="PRODUCT">Sản phẩm</option>
            <option value="INVENTORY">Tồn kho</option>
            <option value="COUPON">Mã giảm giá</option>
            <option value="CUSTOMER">Khách hàng</option>
          </select>
          <input type="date" value={filters.fromDate} onChange={e => { setFilters({ ...filters, fromDate: e.target.value }); setPage(1); }}
            className="border rounded-lg px-3 py-2 text-sm" placeholder="Từ ngày" />
          <input type="date" value={filters.toDate} onChange={e => { setFilters({ ...filters, toDate: e.target.value }); setPage(1); }}
            className="border rounded-lg px-3 py-2 text-sm" placeholder="Đến ngày" />
        </div>
      </div>

      {/* Table */}
      <div className="card overflow-x-auto">
        {loading ? (
          <div className="flex items-center justify-center h-32">
            <div className="animate-spin h-8 w-8 border-4 border-blue-500 border-t-transparent rounded-full"></div>
          </div>
        ) : (
          <>
            <table className="w-full">
              <thead>
                <tr className="border-b border-gray-200">
                  <th className="text-left py-3 px-3 text-sm font-semibold text-gray-600">Thời gian</th>
                  <th className="text-left py-3 px-3 text-sm font-semibold text-gray-600">Người dùng</th>
                  <th className="text-center py-3 px-3 text-sm font-semibold text-gray-600">Hành động</th>
                  <th className="text-left py-3 px-3 text-sm font-semibold text-gray-600">Đối tượng</th>
                  <th className="text-left py-3 px-3 text-sm font-semibold text-gray-600">IP</th>
                </tr>
              </thead>
              <tbody>
                {logs.map((log) => (
                  <tr key={log.auditLogId} className="border-b border-gray-100 hover:bg-gray-50">
                    <td className="py-3 px-3 text-xs text-gray-500">
                      {new Date(log.createdAt).toLocaleString('vi-VN')}
                    </td>
                    <td className="py-3 px-3 text-sm">
                      <span className="font-medium">{log.userName}</span>
                      <div className="text-xs text-gray-400">{log.userType}</div>
                    </td>
                    <td className="py-3 px-3 text-center">
                      <span className={`px-2 py-1 rounded-full text-xs font-medium ${ACTION_COLORS[log.action] || 'bg-gray-100 text-gray-600'}`}>
                        {log.action}
                      </span>
                    </td>
                    <td className="py-3 px-3 text-sm">
                      <span className="font-medium">{log.entityType}</span>
                      {log.entityId && <span className="text-gray-400 ml-1">#{log.entityId}</span>}
                    </td>
                    <td className="py-3 px-3 text-xs text-gray-400 font-mono">{log.ipAddress || '-'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
            {logs.length === 0 && <p className="text-center text-gray-500 py-8">Chưa có nhật ký nào</p>}

            {/* Pagination */}
            {totalPages > 1 && (
              <div className="flex items-center justify-between pt-4 border-t mt-4">
                <span className="text-sm text-gray-500">Trang {page}/{totalPages} ({totalCount} bản ghi)</span>
                <div className="flex gap-2">
                  <button onClick={() => setPage(p => Math.max(1, p - 1))} disabled={page === 1}
                    className="px-3 py-1 border rounded text-sm disabled:opacity-50">← Trước</button>
                  <button onClick={() => setPage(p => Math.min(totalPages, p + 1))} disabled={page === totalPages}
                    className="px-3 py-1 border rounded text-sm disabled:opacity-50">Sau →</button>
                </div>
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
}
