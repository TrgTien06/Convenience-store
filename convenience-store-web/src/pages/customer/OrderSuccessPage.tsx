import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';

export default function OrderSuccessPage() {
  const [showConfetti, setShowConfetti] = useState(true);

  useEffect(() => {
    const timer = setTimeout(() => setShowConfetti(false), 5000);
    return () => clearTimeout(timer);
  }, []);

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col items-center justify-center p-4 relative overflow-hidden">
      {/* Confetti Animation Elements */}
      {showConfetti && (
        <div className="absolute inset-0 pointer-events-none overflow-hidden">
          {[...Array(50)].map((_, i) => (
            <div
              key={i}
              className="absolute w-3 h-3 rounded-sm"
              style={{
                left: `${Math.random() * 100}%`,
                top: `-20px`,
                backgroundColor: ['#ef4444', '#3b82f6', '#10b981', '#f59e0b', '#8b5cf6'][Math.floor(Math.random() * 5)],
                animation: `confetti-fall ${Math.random() * 3 + 2}s linear forwards`,
                animationDelay: `${Math.random() * 2}s`
              }}
            />
          ))}
        </div>
      )}

      <div className="max-w-lg w-full bg-white rounded-3xl shadow-xl p-10 text-center relative z-10 animate-scale-in">
        {/* Animated Checkmark */}
        <div className="w-24 h-24 mx-auto mb-6 bg-green-100 rounded-full flex items-center justify-center">
          <svg className="w-12 h-12 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth="3"
              d="M5 13l4 4L19 7"
              className="animate-[checkmark_0.8s_ease-out_forwards]"
              style={{ strokeDasharray: 100, strokeDashoffset: 100 }}
            />
          </svg>
        </div>

        <h1 className="text-3xl font-bold text-gray-800 mb-4 animate-fade-in-up delay-100">
          Đặt hàng thành công!
        </h1>
        
        <p className="text-gray-500 mb-8 animate-fade-in-up delay-200">
          Cảm ơn bạn đã mua sắm tại <span className="font-semibold text-blue-600">HTT</span>.
          <br />
          Đơn hàng của bạn đang được xử lý và sẽ sớm được giao đến bạn.
        </p>

        <div className="flex flex-col sm:flex-row gap-3 justify-center animate-fade-in-up delay-300">
          <Link
            to="/my-orders"
            className="flex-1 bg-white text-blue-600 px-6 py-3 rounded-xl font-semibold border-2 border-blue-600 hover:bg-blue-50 transition-all duration-200"
          >
            Xem đơn hàng
          </Link>
          <Link
            to="/products"
            className="flex-1 bg-blue-600 text-white px-6 py-3 rounded-xl font-semibold hover:bg-blue-700 transition-all duration-200 shadow-lg shadow-blue-500/30 hover:shadow-xl hover:shadow-blue-500/40 hover:-translate-y-0.5"
          >
            Tiếp tục mua sắm
          </Link>
        </div>
      </div>
    </div>
  );
}
