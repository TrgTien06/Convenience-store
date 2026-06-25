import { useState, useEffect } from 'react';
import { Outlet, NavLink, Link, useNavigate } from 'react-router-dom';
import {
  HiOutlineShoppingCart,
  HiOutlineMenu,
  HiOutlineX,
  HiOutlineArrowUp,
} from 'react-icons/hi';
import useAuthStore from '../../stores/authStore';
import useCartStore from '../../stores/cartStore';
import SearchBar from '../customer/SearchBar';
import NotificationBell from '../NotificationBell';
import toast from 'react-hot-toast';

export default function CustomerLayout() {
  const [menuOpen, setMenuOpen] = useState(false);
  const [scrolled, setScrolled] = useState(false);
  const [showTopBtn, setShowTopBtn] = useState(false);
  
  const { isAuthenticated, user, logout } = useAuthStore();
  const cartCount = useCartStore((state) => state.items.length);
  const navigate = useNavigate();

  useEffect(() => {
    const handleScroll = () => {
      setScrolled(window.scrollY > 20);
      setShowTopBtn(window.scrollY > 400);
    };
    window.addEventListener('scroll', handleScroll);
    return () => window.removeEventListener('scroll', handleScroll);
  }, []);

  const scrollToTop = () => {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleLogout = () => {
    logout();
    navigate('/');
    toast('Đã đăng xuất!');
  };

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col">
      {/* ===== HEADER ===== */}
      <header 
        className={`sticky top-0 z-40 transition-all duration-300 ${
          scrolled 
            ? 'bg-white/90 backdrop-blur-md shadow-md py-1 border-b border-gray-100' 
            : 'bg-white border-b-2 border-blue-600 shadow-sm py-2'
        }`}
      >
        <div className="max-w-7xl mx-auto px-4">
          <div className="flex items-center justify-between h-14">
            {/* Logo */}
            <Link to="/" className="flex items-center gap-2 shrink-0 group">
              <span className="text-2xl transition-transform group-hover:scale-110">🏪</span>
              <span className="text-xl font-bold bg-gradient-to-r from-blue-700 to-indigo-700 bg-clip-text text-transparent">HTT</span>
            </Link>

            {/* Desktop Nav */}
            <nav className="hidden md:flex items-center gap-6 ml-8">
              <NavLink
                to="/"
                end
                className={({ isActive }) =>
                  `text-sm font-medium transition-all duration-200 relative after:content-[''] after:absolute after:left-0 after:bottom-[-4px] after:h-[2px] after:bg-blue-600 after:transition-all after:duration-300 ${
                    isActive
                      ? 'text-blue-600 after:w-full'
                      : 'text-gray-600 hover:text-blue-600 after:w-0 hover:after:w-full'
                  }`
                }
              >
                Trang chủ
              </NavLink>
              <NavLink
                to="/stores"
                className={({ isActive }) =>
                  `text-sm font-medium transition-all duration-200 relative after:content-[''] after:absolute after:left-0 after:bottom-[-4px] after:h-[2px] after:bg-blue-600 after:transition-all after:duration-300 ${
                    isActive
                      ? 'text-blue-600 after:w-full'
                      : 'text-gray-600 hover:text-blue-600 after:w-0 hover:after:w-full'
                  }`
                }
              >
                Cửa hàng
              </NavLink>
              <NavLink
                to="/products"
                className={({ isActive }) =>
                  `text-sm font-medium transition-all duration-200 relative after:content-[''] after:absolute after:left-0 after:bottom-[-4px] after:h-[2px] after:bg-blue-600 after:transition-all after:duration-300 ${
                    isActive
                      ? 'text-blue-600 after:w-full'
                      : 'text-gray-600 hover:text-blue-600 after:w-0 hover:after:w-full'
                  }`
                }
              >
                Sản phẩm
              </NavLink>
              {isAuthenticated && (
                <>
                  <NavLink
                    to="/my-orders"
                    className={({ isActive }) =>
                      `text-sm font-medium transition-all duration-200 relative after:content-[''] after:absolute after:left-0 after:bottom-[-4px] after:h-[2px] after:bg-blue-600 after:transition-all after:duration-300 ${
                        isActive
                          ? 'text-blue-600 after:w-full'
                          : 'text-gray-600 hover:text-blue-600 after:w-0 hover:after:w-full'
                      }`
                    }
                  >
                    Đơn hàng
                  </NavLink>
                  <NavLink
                    to="/wishlist"
                    className={({ isActive }) =>
                      `text-sm font-medium transition-all duration-200 relative after:content-[''] after:absolute after:left-0 after:bottom-[-4px] after:h-[2px] after:bg-red-500 after:transition-all after:duration-300 ${
                        isActive
                          ? 'text-red-500 after:w-full'
                          : 'text-gray-600 hover:text-red-500 after:w-0 hover:after:w-full'
                      }`
                    }
                  >
                    ❤️ Yêu thích
                  </NavLink>
                </>
              )}
            </nav>

            {/* Search Bar */}
            <div className="hidden md:block flex-1 max-w-md mx-4">
              <SearchBar />
            </div>

            {/* Right Actions */}
            <div className="flex items-center gap-3">
              {/* Notification Bell */}
              {isAuthenticated && user?.role === 'CUSTOMER' && (
                <NotificationBell userType="CUSTOMER" userId={user.userId} />
              )}

              {/* Cart */}
              <Link
                to="/cart"
                className="relative p-2 text-gray-600 hover:text-blue-600 transition-colors group"
              >
                <HiOutlineShoppingCart size={24} className="group-hover:scale-110 transition-transform" />
                {cartCount > 0 && (
                  <span className="absolute -top-1 -right-1 bg-red-500 text-white text-xs w-5 h-5 rounded-full flex items-center justify-center font-medium animate-scale-in shadow-sm shadow-red-500/50">
                    {cartCount}
                  </span>
                )}
              </Link>

              {/* User */}
              {isAuthenticated ? (
                <div className="hidden md:flex items-center gap-3 ml-2 border-l pl-4 border-gray-200">
                  <Link
                    to="/profile"
                    className="text-sm font-medium text-gray-700 hover:text-blue-600 transition-colors flex items-center gap-2"
                  >
                    <div className="w-8 h-8 rounded-full bg-blue-100 text-blue-700 flex items-center justify-center text-xs">
                      {user?.fullName?.charAt(0) || '👤'}
                    </div>
                    <span className="hidden lg:block">{user?.fullName}</span>
                  </Link>
                  <button
                    onClick={handleLogout}
                    className="text-sm text-red-500 hover:text-red-600 hover:bg-red-50 px-3 py-1.5 rounded-lg transition-all font-medium"
                  >
                    Đăng xuất
                  </button>
                </div>
              ) : (
                <Link
                  to="/customer-login"
                  className="hidden md:flex items-center gap-2 bg-gradient-to-r from-blue-600 to-indigo-600 text-white text-sm font-medium px-5 py-2 rounded-xl hover:shadow-lg hover:shadow-blue-500/30 transition-all hover:-translate-y-0.5 ml-2"
                >
                  Đăng nhập
                </Link>
              )}

              {/* Mobile menu button */}
              <button
                onClick={() => setMenuOpen(!menuOpen)}
                className="md:hidden p-2 text-gray-600 hover:bg-gray-100 rounded-lg transition-colors"
              >
                {menuOpen ? <HiOutlineX size={24} /> : <HiOutlineMenu size={24} />}
              </button>
            </div>
          </div>

          {/* ===== MOBILE MENU ===== */}
          <div className={`md:hidden overflow-hidden transition-all duration-300 ${menuOpen ? 'max-h-96 opacity-100 mt-3 border-t pt-3' : 'max-h-0 opacity-0'}`}>
            <div className="space-y-1 pb-3">
              <div className="px-3 mb-3">
                <SearchBar />
              </div>
              <NavLink to="/" end onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm font-medium text-gray-700 hover:bg-blue-50 hover:text-blue-600 rounded-lg transition-colors">
                🏠 Trang chủ
              </NavLink>
              <NavLink to="/stores" onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm font-medium text-gray-700 hover:bg-blue-50 hover:text-blue-600 rounded-lg transition-colors">
                🏪 Cửa hàng
              </NavLink>
              <NavLink to="/products" onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm font-medium text-gray-700 hover:bg-blue-50 hover:text-blue-600 rounded-lg transition-colors">
                📦 Sản phẩm
              </NavLink>
              <NavLink to="/cart" onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm font-medium text-gray-700 hover:bg-blue-50 hover:text-blue-600 rounded-lg transition-colors">
                🛒 Giỏ hàng ({cartCount})
              </NavLink>
              {isAuthenticated ? (
                <>
                  <NavLink to="/my-orders" onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm font-medium text-gray-700 hover:bg-blue-50 hover:text-blue-600 rounded-lg transition-colors">
                    📋 Đơn hàng của tôi
                  </NavLink>
                  <NavLink to="/wishlist" onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm font-medium text-gray-700 hover:bg-red-50 hover:text-red-500 rounded-lg transition-colors">
                    ❤️ Yêu thích
                  </NavLink>
                  <NavLink to="/profile" onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm font-medium text-gray-700 hover:bg-blue-50 hover:text-blue-600 rounded-lg transition-colors">
                    👤 Tài khoản ({user?.fullName})
                  </NavLink>
                  <button onClick={() => { setMenuOpen(false); handleLogout(); }} className="block w-full text-left px-3 py-2.5 text-sm font-medium text-red-500 hover:bg-red-50 rounded-lg transition-colors">
                    🚪 Đăng xuất
                  </button>
                </>
              ) : (
                <NavLink to="/customer-login" onClick={() => setMenuOpen(false)} className="block px-3 py-2.5 text-sm text-blue-600 font-medium hover:bg-blue-50 rounded-lg transition-colors text-center bg-blue-50 mt-2">
                  🔑 Đăng nhập
                </NavLink>
              )}
            </div>
          </div>
        </div>
      </header>

      {/* ===== MAIN CONTENT ===== */}
      <main className="flex-1">
        <Outlet />
      </main>

      {/* ===== FOOTER ===== */}
      <footer className="bg-gradient-to-br from-slate-900 to-slate-800 text-white mt-12 pt-16 pb-8 border-t-4 border-blue-600 relative overflow-hidden">
        {/* Decorative background elements for footer */}
        <div className="absolute top-0 right-0 w-64 h-64 bg-blue-500/5 rounded-full translate-x-1/2 -translate-y-1/2" />
        <div className="absolute bottom-0 left-0 w-80 h-80 bg-indigo-500/5 rounded-full -translate-x-1/2 translate-y-1/2" />
        
        <div className="max-w-7xl mx-auto px-4 relative z-10">
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-10 mb-12">
            
            {/* Column 1: About */}
            <div className="space-y-4">
              <Link to="/" className="flex items-center gap-2 mb-4">
                <span className="text-3xl">🏪</span>
                <span className="text-2xl font-bold bg-gradient-to-r from-blue-400 to-indigo-400 bg-clip-text text-transparent">HTT Vietnam</span>
              </Link>
              <p className="text-slate-400 text-sm leading-relaxed">
                Cửa hàng tiện lợi 24/7. Giải pháp mua sắm nhanh chóng, tiện lợi với hàng ngàn sản phẩm chất lượng mỗi ngày.
              </p>
            </div>

            {/* Column 2: Links */}
            <div>
              <h3 className="text-lg font-bold mb-5 text-slate-200">Khám phá</h3>
              <ul className="space-y-3">
                <li><Link to="/products" className="text-slate-400 hover:text-blue-400 transition-colors text-sm">Sản phẩm mới</Link></li>
                <li><Link to="/products?category=sale" className="text-slate-400 hover:text-blue-400 transition-colors text-sm">Khuyến mãi & Flash Sale</Link></li>
                <li><Link to="/stores" className="text-slate-400 hover:text-blue-400 transition-colors text-sm">Hệ thống cửa hàng</Link></li>
                <li><Link to="/" className="text-slate-400 hover:text-blue-400 transition-colors text-sm">Chính sách giao hàng</Link></li>
              </ul>
            </div>

            {/* Column 3: Contact */}
            <div>
              <h3 className="text-lg font-bold mb-5 text-slate-200">Liên hệ</h3>
              <ul className="space-y-3 text-sm text-slate-400">
                <li className="flex items-start gap-3">
                  <span className="text-blue-400 mt-1">📍</span>
                  <span>123 Đường Nguyễn Huệ, Quận 1,<br/>TP. Hồ Chí Minh, Việt Nam</span>
                </li>
                <li className="flex items-center gap-3">
                  <span className="text-blue-400">📞</span>
                  <a href="tel:0365627704" className="hover:text-blue-400 transition-colors">03656.27704</a>
                </li>
                <li className="flex items-center gap-3">
                  <span className="text-blue-400">✉️</span>
                  <a href="mailto:trungtien.2808gl@gmail.com" className="hover:text-blue-400 transition-colors">trungtien.2808gl@gmail.com</a>
                </li>
              </ul>
            </div>

            {/* Column 4: Newsletter */}
            <div>
              <h3 className="text-lg font-bold mb-5 text-slate-200">Đăng ký nhận tin</h3>
              <p className="text-slate-400 text-sm mb-4">Nhận thông tin về các ưu đãi mới nhất.</p>
              <form className="flex gap-2" onSubmit={(e) => { e.preventDefault(); toast.success('Đã đăng ký nhận tin!'); }}>
                <input 
                  type="email" 
                  placeholder="Email của bạn..." 
                  className="bg-slate-800 border border-slate-700 text-slate-200 text-sm rounded-lg px-4 py-2.5 focus:outline-none focus:border-blue-500 w-full transition-colors"
                  required
                />
                <button type="submit" className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2.5 rounded-lg transition-colors whitespace-nowrap">
                  Gửi
                </button>
              </form>
              
              <div className="flex gap-4 mt-6">
                <a href="https://www.facebook.com/htt.2808" target="_blank" rel="noreferrer" className="w-10 h-10 rounded-full bg-slate-800 flex items-center justify-center text-slate-400 hover:bg-blue-600 hover:text-white transition-all">
                  <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M9 8h-3v4h3v12h5v-12h3.642l.358-4h-4v-1.667c0-.955.192-1.333 1.115-1.333h2.885v-5h-3.808c-3.596 0-5.192 1.583-5.192 4.615v3.385z"/></svg>
                </a>
                <a href="#" className="w-10 h-10 rounded-full bg-slate-800 flex items-center justify-center text-slate-400 hover:bg-pink-600 hover:text-white transition-all">
                  <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M12 2.163c3.204 0 3.584.012 4.85.07 3.252.148 4.771 1.691 4.919 4.919.058 1.265.069 1.645.069 4.849 0 3.205-.012 3.584-.069 4.849-.149 3.225-1.664 4.771-4.919 4.919-1.266.058-1.644.07-4.85.07-3.204 0-3.584-.012-4.849-.07-3.26-.149-4.771-1.699-4.919-4.92-.058-1.265-.07-1.644-.07-4.849 0-3.204.013-3.583.07-4.849.149-3.227 1.664-4.771 4.919-4.919 1.266-.057 1.645-.069 4.849-.069zm0-2.163c-3.259 0-3.667.014-4.947.072-4.358.2-6.78 2.618-6.98 6.98-.059 1.281-.073 1.689-.073 4.948 0 3.259.014 3.668.072 4.948.2 4.358 2.618 6.78 6.98 6.98 1.281.058 1.689.072 4.948.072 3.259 0 3.668-.014 4.948-.072 4.354-.2 6.782-2.618 6.979-6.98.059-1.28.073-1.689.073-4.948 0-3.259-.014-3.667-.072-4.947-.196-4.354-2.617-6.78-6.979-6.98-1.281-.059-1.69-.073-4.949-.073zm0 5.838c-3.403 0-6.162 2.759-6.162 6.162s2.759 6.163 6.162 6.163 6.162-2.759 6.162-6.163c0-3.403-2.759-6.162-6.162-6.162zm0 10.162c-2.209 0-4-1.79-4-4 0-2.209 1.791-4 4-4s4 1.791 4 4c0 2.21-1.791 4-4 4zm6.406-11.845c-.796 0-1.441.645-1.441 1.44s.645 1.44 1.441 1.44c.795 0 1.439-.645 1.439-1.44s-.644-1.44-1.439-1.44z"/></svg>
                </a>
              </div>
            </div>
          </div>
          
          <div className="border-t border-slate-700/50 pt-8 flex flex-col md:flex-row justify-between items-center gap-4 text-slate-500 text-sm">
            <p>&copy; {new Date().getFullYear()} HTT Vietnam. All rights reserved.</p>
            <div className="flex gap-4">
              <Link to="/" className="hover:text-slate-300 transition-colors">Điều khoản</Link>
              <Link to="/" className="hover:text-slate-300 transition-colors">Bảo mật</Link>
            </div>
          </div>
        </div>
      </footer>

      {/* ===== SCROLL TO TOP BUTTON ===== */}
      <button
        onClick={scrollToTop}
        className={`fixed bottom-6 right-6 p-3 bg-blue-600 text-white rounded-full shadow-lg shadow-blue-500/30 hover:bg-blue-700 transition-all duration-300 z-50 ${
          showTopBtn ? 'opacity-100 translate-y-0' : 'opacity-0 translate-y-10 pointer-events-none'
        }`}
        aria-label="Scroll to top"
      >
        <HiOutlineArrowUp size={24} />
      </button>
    </div>
  );
}
