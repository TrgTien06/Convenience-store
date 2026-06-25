import { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { HiOutlineSearch, HiOutlineX } from 'react-icons/hi';
import axiosClient from '../../api/axiosClient';
import { formatCurrency } from '../../utils/format';

interface SearchResult {
  productId: number;
  name: string;
  unitPrice: number;
  imageUrl: string;
}

export default function SearchBar() {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<SearchResult[]>([]);
  const [showDropdown, setShowDropdown] = useState(false);
  const [loading, setLoading] = useState(false);
  const wrapperRef = useRef<HTMLDivElement>(null);
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const navigate = useNavigate();

  // Close dropdown when clicking outside
  useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (wrapperRef.current && !wrapperRef.current.contains(e.target as Node)) {
        setShowDropdown(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  // Debounced search
  useEffect(() => {
    if (debounceRef.current) clearTimeout(debounceRef.current);

    if (query.trim().length < 2) {
      setResults([]);
      setShowDropdown(false);
      return;
    }

    debounceRef.current = setTimeout(() => {
      const doSearch = async () => {
        setLoading(true);
        try {
          const res = await axiosClient.get('/Products', { params: { search: query } });
          const data = res.data;
          const products = Array.isArray(data) ? data : data?.data || data?.items || [];
          setResults(products.slice(0, 6));
          setShowDropdown(true);
        } catch {
          setResults([]);
        } finally {
          setLoading(false);
        }
      };
      doSearch();
    }, 300);

    return () => {
      if (debounceRef.current) clearTimeout(debounceRef.current);
    };
  }, [query]);

  const handleSelect = (productId: number) => {
    setShowDropdown(false);
    setQuery('');
    navigate(`/products/${productId}`);
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (query.trim()) {
      setShowDropdown(false);
      navigate(`/products?search=${encodeURIComponent(query.trim())}`);
      setQuery('');
    }
  };

  return (
    <div ref={wrapperRef} className="relative w-full max-w-md">
      <form onSubmit={handleSubmit} className="relative">
        <HiOutlineSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={18} />
        <input
          type="text"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          onFocus={() => results.length > 0 && setShowDropdown(true)}
          placeholder="Tìm kiếm sản phẩm..."
          className="w-full pl-10 pr-10 py-2 border border-gray-300 rounded-full text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
        />
        {query && (
          <button
            type="button"
            onClick={() => { setQuery(''); setShowDropdown(false); }}
            className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-gray-600"
          >
            <HiOutlineX size={16} />
          </button>
        )}
      </form>

      {/* Dropdown Results */}
      {showDropdown && (
        <div className="absolute top-full left-0 right-0 mt-1 bg-white rounded-xl shadow-lg border z-50 overflow-hidden">
          {loading ? (
            <div className="p-4 text-center text-sm text-gray-500">Đang tìm...</div>
          ) : results.length === 0 ? (
            <div className="p-4 text-center text-sm text-gray-500">Không tìm thấy sản phẩm</div>
          ) : (
            <>
              {results.map((item) => (
                <button
                  key={item.productId}
                  onClick={() => handleSelect(item.productId)}
                  className="w-full flex items-center gap-3 p-3 hover:bg-gray-50 transition-colors text-left"
                >
                  <div className="w-10 h-10 bg-gray-100 rounded-lg overflow-hidden flex-shrink-0">
                    {item.imageUrl ? (
                      <img src={item.imageUrl} alt="" className="w-full h-full object-cover" />
                    ) : (
                      <div className="w-full h-full flex items-center justify-center text-gray-300 text-sm">📦</div>
                    )}
                  </div>
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-medium text-gray-800 truncate">{item.name}</p>
                    <p className="text-sm text-blue-600 font-medium">{formatCurrency(item.unitPrice)}</p>
                  </div>
                </button>
              ))}
              <button
                onClick={handleSubmit as any}
                className="w-full p-3 text-sm text-blue-600 font-medium hover:bg-blue-50 border-t"
              >
                Xem tất cả kết quả chờ &quot;{query}&quot; →
              </button>
            </>
          )}
        </div>
      )}
    </div>
  );
}