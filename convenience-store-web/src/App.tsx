import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { Toaster } from 'react-hot-toast';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';

// Auth
import LoginPage from './pages/auth/LoginPage';
import CustomerLoginPage from './pages/auth/CustomerLoginPage';
import RegisterPage from './pages/auth/RegisterPage';

// Admin
import AdminLayout from './components/layout/AdminLayout';
import AdminDashboard from './pages/admin/AdminDashboard';
import AdminProducts from './pages/admin/AdminProducts';
import AdminCategories from './pages/admin/AdminCategories';
import AdminInventory from './pages/admin/AdminInventory';
import AdminOrders from './pages/admin/AdminOrders';
import AdminFlashSales from './pages/admin/AdminFlashSales';
import AdminDatabasePage from './pages/admin/AdminDatabasePage';
import AdminCoupons from './pages/admin/AdminCoupons';
import AdminAuditLogs from './pages/admin/AdminAuditLogs';
import AdminReturns from './pages/admin/AdminReturns';
import AdminCustomers from './pages/admin/AdminCustomers';
import AdminStores from './pages/admin/AdminStores';
import AdminStaff from './pages/admin/AdminStaff';
import AdminProductLots from './pages/admin/AdminProductLots';

// Customer
import CustomerLayout from './components/layout/CustomerLayout';
import HomePage from './pages/customer/HomePage';
import ProductsPage from './pages/customer/ProductsPage';
import ProductDetailPage from './pages/customer/ProductDetailPage';
import CartPage from './pages/customer/CartPage';
import CheckoutPage from './pages/customer/CheckoutPage';
import OrderSuccessPage from './pages/customer/OrderSuccessPage';
import MyOrdersPage from './pages/customer/MyOrdersPage';
import ProfilePage from './pages/customer/ProfilePage';
import WishlistPage from './pages/customer/WishlistPage';

import useAuthStore from './stores/authStore';
import StoreLocatorPage from './pages/customer/StoreLocatorPage';

const queryClient = new QueryClient();

function PrivateRoute({ children }: { children: React.ReactNode }) {
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated);
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }
  return <>{children}</>;
}

function CustomerPrivateRoute({ children }: { children: React.ReactNode }) {
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated);
  if (!isAuthenticated) {
    return <Navigate to="/customer-login" replace />;
  }
  return <>{children}</>;
}

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Toaster position="top-right" />
        <Routes>
          {/* Auth */}
          <Route path="/login" element={<LoginPage />} />
          <Route path="/customer-login" element={<CustomerLoginPage />} />
          <Route path="/register" element={<RegisterPage />} />

          {/* Customer Pages */}
          <Route element={<CustomerLayout />}>
            <Route path="/" element={<HomePage />} />
            <Route path="/products" element={<ProductsPage />} />
            <Route path="/products/:id" element={<ProductDetailPage />} />
            <Route path="/cart" element={<CartPage />} />
            <Route path="/checkout" element={<CustomerPrivateRoute><CheckoutPage /></CustomerPrivateRoute>} />
            <Route path="/order-success" element={<OrderSuccessPage />} />
            <Route path="/my-orders" element={<CustomerPrivateRoute><MyOrdersPage /></CustomerPrivateRoute>} />
            <Route path="/wishlist" element={<CustomerPrivateRoute><WishlistPage /></CustomerPrivateRoute>} />
            <Route path="/stores" element={<StoreLocatorPage />} />
            <Route path="/profile" element={<CustomerPrivateRoute><ProfilePage /></CustomerPrivateRoute>} />
          </Route>

          {/* Admin Pages */}
          <Route
            path="/admin"
            element={
              <PrivateRoute>
                <AdminLayout />
              </PrivateRoute>
            }
          >
            <Route index element={<AdminDashboard />} />
            <Route path="products" element={<AdminProducts />} />
            <Route path="categories" element={<AdminCategories />} />
            <Route path="inventory" element={<AdminInventory />} />
            <Route path="orders" element={<AdminOrders />} />
            <Route path="flash-sales" element={<AdminFlashSales />} />
            <Route path="coupons" element={<AdminCoupons />} />
            <Route path="returns" element={<AdminReturns />} />
            <Route path="customers" element={<AdminCustomers />} />
            <Route path="stores" element={<AdminStores />} />
            <Route path="staff" element={<AdminStaff />} />
            <Route path="product-lots" element={<AdminProductLots />} />
            <Route path="audit-logs" element={<AdminAuditLogs />} />
            <Route path="database" element={<AdminDatabasePage />} />
          </Route>

          {/* Fallback */}
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  );
}

export default App;
