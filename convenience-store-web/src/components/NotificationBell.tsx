import { useState, useEffect, useRef } from 'react';
import { HiOutlineBell } from 'react-icons/hi';
import axiosClient from '../api/axiosClient';

interface Notification {
  notificationId: number;
  title: string;
  message: string;
  type: string;
  referenceType?: string;
  referenceId?: number;
  isRead: string;
  createdAt: string;
}

interface Props {
  userType: string;
  userId: number;
}

const TYPE_ICONS: Record<string, string> = {
  ORDER: '📦',
  PROMOTION: '🏷️',
  STOCK: '⚠️',
  SYSTEM: '🔔',
  INFO: 'ℹ️',
};

export default function NotificationBell({ userType, userId }: Props) {
  const [notifications, setNotifications] = useState<Notification[]>([]);
  const [unreadCount, setUnreadCount] = useState(0);
  const [open, setOpen] = useState(false);
  const ref = useRef<HTMLDivElement>(null);

  const fetchNotifications = async () => {
    try {
      const [listRes, countRes] = await Promise.all([
        axiosClient.get(`/Notifications/${userType}/${userId}?page=1&pageSize=10`),
        axiosClient.get(`/Notifications/${userType}/${userId}/count`),
      ]);
      setNotifications(listRes.data?.data || []);
      setUnreadCount(countRes.data?.data?.unread || 0);
    } catch { /* ignore */ }
  };

  useEffect(() => {
    if (userId) {
      fetchNotifications();
      const interval = setInterval(fetchNotifications, 30000); // Poll every 30s
      return () => clearInterval(interval);
    }
  }, [userId, userType]);

  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (ref.current && !ref.current.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const markAsRead = async (id: number) => {
    try {
      await axiosClient.put(`/Notifications/${id}/read?userId=${userId}`);
      fetchNotifications();
    } catch { /* ignore */ }
  };

  const markAllRead = async () => {
    try {
      await axiosClient.put(`/Notifications/${userType}/${userId}/read-all`);
      fetchNotifications();
    } catch { /* ignore */ }
  };

  const timeAgo = (dateStr: string) => {
    const diff = Date.now() - new Date(dateStr).getTime();
    const mins = Math.floor(diff / 60000);
    if (mins < 1) return 'Vừa xong';
    if (mins < 60) return `${mins} phút trước`;
    const hours = Math.floor(mins / 60);
    if (hours < 24) return `${hours} giờ trước`;
    const days = Math.floor(hours / 24);
    return `${days} ngày trước`;
  };

  return (
    <div ref={ref} className="relative">
      <button onClick={() => setOpen(!open)} className="relative p-2 rounded-lg hover:bg-gray-100 transition-colors">
        <HiOutlineBell size={22} className="text-gray-600" />
        {unreadCount > 0 && (
          <span className="absolute -top-1 -right-1 bg-red-500 text-white text-xs w-5 h-5 rounded-full flex items-center justify-center font-bold animate-pulse">
            {unreadCount > 9 ? '9+' : unreadCount}
          </span>
        )}
      </button>

      {open && (
        <div className="absolute right-0 top-full mt-2 w-80 bg-white rounded-xl shadow-xl border border-gray-200 z-50 overflow-hidden">
          <div className="flex items-center justify-between px-4 py-3 bg-gray-50 border-b">
            <h3 className="font-semibold text-sm text-gray-700">🔔 Thông báo</h3>
            {unreadCount > 0 && (
              <button onClick={markAllRead} className="text-xs text-blue-600 hover:underline">
                Đọc tất cả
              </button>
            )}
          </div>
          <div className="max-h-80 overflow-y-auto">
            {notifications.length === 0 ? (
              <p className="text-center text-gray-400 py-8 text-sm">Không có thông báo</p>
            ) : (
              notifications.map((n) => (
                <div key={n.notificationId}
                  onClick={() => n.isRead === 'N' && markAsRead(n.notificationId)}
                  className={`px-4 py-3 border-b border-gray-100 cursor-pointer hover:bg-gray-50 transition-colors
                    ${n.isRead === 'N' ? 'bg-blue-50/50' : ''}`}>
                  <div className="flex items-start gap-2">
                    <span className="text-lg mt-0.5">{TYPE_ICONS[n.type] || '🔔'}</span>
                    <div className="flex-1 min-w-0">
                      <p className={`text-sm ${n.isRead === 'N' ? 'font-semibold text-gray-800' : 'text-gray-600'}`}>
                        {n.title}
                      </p>
                      <p className="text-xs text-gray-500 mt-0.5 truncate">{n.message}</p>
                      <p className="text-xs text-gray-400 mt-1">{timeAgo(n.createdAt)}</p>
                    </div>
                    {n.isRead === 'N' && <div className="w-2 h-2 bg-blue-500 rounded-full mt-2 flex-shrink-0"></div>}
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}
    </div>
  );
}
