import { useState, useEffect } from 'react';
import { HiOutlineLocationMarker, HiOutlinePhone, HiOutlineClock } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import type { Store } from '../../types';

export default function StoreLocatorPage() {
  const [stores, setStores] = useState<Store[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedStore, setSelectedStore] = useState<Store | null>(null);

  useEffect(() => {
    const fetchStores = async () => {
      setLoading(true);
      try {
        const res = await axiosClient.get('/Stores');
        const data = res.data;
        const items = Array.isArray(data) ? data : data?.data || [];
        setStores(items.filter((s: Store) => s.isActive === 'Y'));
      } catch (err) {
        console.error('Fetch stores error:', err);
        // Fallback: mock data
        setStores([
          {
            storeId: 1,
            name: 'HTT Nguyễn Huệ',
            address: '123 Nguyễn Huệ, Quận 1, TP.HCM',
            phone: '028-1234-5678',
            isActive: 'Y',
          },
          {
            storeId: 2,
            name: 'HTT Lê Lợi',
            address: '456 Lê Lợi, Gò Vấp, TP.HCM',
            phone: '028-8765-4321',
            isActive: 'Y',
          },
          {
            storeId: 3,
            name: 'HTT Phạm Văn Đồng',
            address: '789 Phạm Văn Đồng, Thủ Đức, TP.HCM',
            phone: '028-1111-2222',
            isActive: 'Y',
          },
        ]);
      } finally {
        setLoading(false);
      }
    };
    fetchStores();
  }, []);

  return (
    <div className="max-w-7xl mx-auto px-4 py-8">
      <div className="text-center mb-10 animate-fade-in-up">
        <h1 className="text-3xl font-bold text-gray-800 mb-3 flex items-center justify-center gap-3">
          <span className="text-4xl">🗺️</span> Hệ thống cửa hàng HTT
        </h1>
        <p className="text-gray-500">Tìm cửa hàng gần bạn nhất để trải nghiệm mua sắm tuyệt vời</p>
      </div>

      {loading ? (
        <div className="flex items-center justify-center h-64">
          <div className="animate-spin h-12 w-12 border-4 border-blue-600 border-t-transparent rounded-full shadow-lg"></div>
        </div>
      ) : (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Store List */}
          <div className="lg:col-span-1 flex flex-col h-[600px]">
            <div className="bg-white p-4 rounded-t-2xl shadow-sm border-b border-gray-100 z-10 relative">
              <div className="flex items-center justify-between">
                <h2 className="font-bold text-gray-800">Danh sách cửa hàng</h2>
                <span className="bg-blue-100 text-blue-700 text-xs font-bold px-3 py-1 rounded-full">
                  {stores.length} cửa hàng
                </span>
              </div>
            </div>
            
            <div className="bg-gray-50 flex-1 overflow-y-auto p-4 space-y-4 rounded-b-2xl shadow-inner custom-scrollbar">
              {stores.map((store, index) => (
                <div
                  key={store.storeId}
                  onClick={() => setSelectedStore(store)}
                  className={`bg-white rounded-xl p-5 cursor-pointer transition-all duration-300 animate-fade-in-up ${
                    selectedStore?.storeId === store.storeId 
                      ? 'ring-2 ring-blue-500 shadow-md scale-[1.02] bg-blue-50/30' 
                      : 'border border-gray-100 shadow-sm hover:shadow-md hover:border-blue-200'
                  }`}
                  style={{ animationDelay: `${index * 0.1}s`, opacity: 0, animationFillMode: 'forwards' }}
                >
                  <h3 className={`font-bold mb-3 flex items-center gap-2 ${
                    selectedStore?.storeId === store.storeId ? 'text-blue-700' : 'text-gray-800'
                  }`}>
                    <span className="text-xl">🏪</span> {store.name}
                  </h3>
                  
                  <div className="space-y-2.5 text-sm">
                    <div className="flex items-start gap-3 text-gray-600">
                      <div className="mt-0.5 bg-blue-100 p-1.5 rounded-lg text-blue-600">
                        <HiOutlineLocationMarker size={16} />
                      </div>
                      <span className="leading-relaxed">{store.address}</span>
                    </div>
                    
                    <div className="flex items-center gap-3 text-gray-600">
                      <div className="bg-green-100 p-1.5 rounded-lg text-green-600">
                        <HiOutlinePhone size={16} />
                      </div>
                      <span className="font-medium">{store.phone}</span>
                    </div>
                    
                    <div className="flex items-center gap-3 text-gray-600">
                      <div className="bg-purple-100 p-1.5 rounded-lg text-purple-600">
                        <HiOutlineClock size={16} />
                      </div>
                      <span className="font-medium text-green-600">Mở cửa 24/7</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          {/* Map Area */}
          <div className="lg:col-span-2">
            <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden h-[600px] flex flex-col relative animate-fade-in">
              {selectedStore ? (
                <>
                  {/* Map Header Overlay */}
                  <div className="absolute top-4 left-4 right-4 bg-white/95 backdrop-blur-sm p-4 rounded-xl shadow-lg z-10 flex items-center justify-between border border-gray-100 animate-slide-down">
                    <div>
                      <h3 className="font-bold text-gray-800 flex items-center gap-2">
                        <span className="text-blue-600"><HiOutlineLocationMarker size={20} /></span>
                        {selectedStore.name}
                      </h3>
                      <p className="text-xs text-gray-500 mt-1">{selectedStore.address}</p>
                    </div>
                    <a
                      href={`https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(selectedStore.address)}`}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="bg-blue-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-blue-700 transition-colors shadow-md flex items-center gap-2"
                    >
                      Mở Google Maps →
                    </a>
                  </div>
                  
                  {/* Embedded Google Maps */}
                  <iframe
                    title="Google Maps"
                    width="100%"
                    height="100%"
                    style={{ border: 0 }}
                    loading="lazy"
                    allowFullScreen
                    referrerPolicy="no-referrer-when-downgrade"
                    src={`https://maps.google.com/maps?q=${encodeURIComponent(selectedStore.address)}&t=&z=15&ie=UTF8&iwloc=&output=embed`}
                    className="w-full h-full object-cover"
                  ></iframe>
                </>
              ) : (
                <div className="flex-1 flex flex-col items-center justify-center p-8 bg-gray-50">
                  <div className="w-32 h-32 bg-blue-100 rounded-full flex items-center justify-center mb-6 animate-float shadow-lg shadow-blue-200">
                    <span className="text-6xl">🗺️</span>
                  </div>
                  <h2 className="text-2xl font-bold text-gray-800 mb-2">Chưa chọn cửa hàng</h2>
                  <p className="text-gray-500 text-center max-w-sm">
                    Vui lòng chọn một cửa hàng từ danh sách bên trái để xem bản đồ và vị trí chi tiết.
                  </p>
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
