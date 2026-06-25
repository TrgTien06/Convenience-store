import { useState } from 'react';
import { Outlet, NavLink, useNavigate } from 'react-router-dom';
import {
  HiOutlineHome, HiOutlineCube, HiOutlineLogout, HiOutlineMenu, HiOutlineX,
  HiOutlineCollection, HiOutlineArchive, HiOutlineLightningBolt, HiOutlineShoppingCart,
  HiOutlineDatabase, HiOutlineTicket, HiOutlineClipboardList, HiOutlineRefresh,
  HiOutlineUsers, HiOutlineOfficeBuilding, HiOutlineIdentification, HiOutlineCalendar
} from 'react-icons/hi';
import useAuthStore from '../../stores/authStore';
import NotificationBell from '../NotificationBell';

const menuItems = [
  { path: '/admin', icon: HiOutlineHome, label: 'Dashboard', end: true },
  { path: '/admin/products', icon: HiOutlineCube, label: 'Sản phẩm' },
  { path: '/admin/categories', icon: HiOutlineCollection, label: 'Danh mục' },
  { path: '/admin/inventory', icon: HiOutlineArchive, label: 'Tồn kho' },
  { path: '/admin/product-lots', icon: HiOutlineCalendar, label: 'Lô hàng / HSD' },
  { path: '/admin/orders', icon: HiOutlineShoppingCart, label: 'Đơn hàng' },
  { path: '/admin/returns', icon: HiOutlineRefresh, label: 'Trả hàng' },
  { path: '/admin/customers', icon: HiOutlineUsers, label: 'Khách hàng' },
  { path: '/admin/stores', icon: HiOutlineOfficeBuilding, label: 'Cửa hàng' },
  { path: '/admin/staff', icon: HiOutlineIdentification, label: 'Nhân viên' },
  { path: '/admin/flash-sales', icon: HiOutlineLightningBolt, label: 'Flash Sale' },
  { path: '/admin/coupons', icon: HiOutlineTicket, label: 'Mã giảm giá' },
  { path: '/admin/audit-logs', icon: HiOutlineClipboardList, label: 'Nhật ký' },
  { path: '/admin/database', icon: HiOutlineDatabase, label: 'Oracle Objects' },
];

export default function AdminLayout() {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const { user, logout } = useAuthStore();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className="flex h-screen bg-gray-100">
      <aside
        className={`${sidebarOpen ? 'w-64' : 'w-16'} bg-blue-800 text-white transition-all duration-300 flex flex-col`}
      >
        <div className="flex items-center justify-between p-4 border-b border-blue-700">
          {sidebarOpen && <span className="text-xl font-bold">🏪 Admin</span>}
          <button onClick={() => setSidebarOpen(!sidebarOpen)} className="p-1 rounded hover:bg-blue-700">
            {sidebarOpen ? <HiOutlineX size={20} /> : <HiOutlineMenu size={20} />}
          </button>
        </div>

        <nav className="flex-1 py-4">
          {menuItems.map((item) => (
            <NavLink
              key={item.path}
              to={item.path}
              end={item.end}
              className={({ isActive }) =>
                `flex items-center gap-3 px-4 py-3 mx-2 rounded-lg transition-colors ${isActive ? 'bg-blue-600 text-white' : 'text-blue-200 hover:bg-blue-700'
                }`
              }
            >
              <item.icon size={22} />
              {sidebarOpen && <span>{item.label}</span>}
            </NavLink>
          ))}
        </nav>

        <div className="border-t border-blue-700 p-4">
          {sidebarOpen && (
            <div className="mb-2 text-sm text-blue-300">
              👤 {user?.fullName || 'Admin'}
            </div>
          )}
          <button
            onClick={handleLogout}
            className="flex items-center gap-2 text-blue-300 hover:text-white transition-colors w-full"
          >
            <HiOutlineLogout size={20} />
            {sidebarOpen && <span>Đăng xuất</span>}
          </button>
        </div>
      </aside>

      <main className="flex-1 overflow-auto">
        <div className="flex items-center justify-end px-6 py-3 bg-white border-b border-gray-200">
          <NotificationBell userType="STAFF" userId={user?.userId || 0} />
        </div>
        <div className="p-6">
          <Outlet />
        </div>
      </main>
    </div>
  );
}
