import { useState, useEffect } from 'react';
import { useParams, Link, useNavigate } from 'react-router-dom';
import { HiOutlineMinus, HiOutlinePlus, HiStar, HiOutlineStar } from 'react-icons/hi';
import toast from 'react-hot-toast';
import axiosClient from '../../api/axiosClient';
import type { Product, Category } from '../../types';
import { formatCurrency } from '../../utils/format';
import useCartStore from '../../stores/cartStore';
import useAuthStore from '../../stores/authStore';

interface Review {
  reviewId: number;
  userName: string;
  rating: number;
  comment: string;
  createdAt: string;
  userId: number;
}

function StarRating({ rating, onRate, interactive = false }: { rating: number; onRate?: (r: number) => void; interactive?: boolean }) {
  return (
    <div className="flex items-center gap-0.5">
      {[1, 2, 3, 4, 5].map((star) => (
        <button
          key={star}
          type="button"
          onClick={() => interactive && onRate?.(star)}
          className={interactive ? 'cursor-pointer hover:scale-110 transition-transform' : 'cursor-default'}
          disabled={!interactive}
        >
          {star <= rating ? (
            <HiStar size={interactive ? 28 : 18} className="text-yellow-400" />
          ) : (
            <HiOutlineStar size={interactive ? 28 : 18} className="text-gray-300" />
          )}
        </button>
      ))}
    </div>
  );
}

export default function ProductDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [product, setProduct] = useState<Product | null>(null);
  const [category, setCategory] = useState<Category | null>(null);
  const [relatedProducts, setRelatedProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(true);
  const [quantity, setQuantity] = useState(1);
  const addItem = useCartStore((state) => state.addItem);
  const { isAuthenticated, user } = useAuthStore();
  const navigate = useNavigate();

  const [reviews, setReviews] = useState<Review[]>([]);
  const [avgRating, setAvgRating] = useState(0);
  const [totalReviews, setTotalReviews] = useState(0);
  const [newRating, setNewRating] = useState(5);
  const [newComment, setNewComment] = useState('');
  const [submittingReview, setSubmittingReview] = useState(false);
  const [showReviewForm, setShowReviewForm] = useState(false);

  useEffect(() => {
    const fetchProduct = async () => {
      setLoading(true);
      try {
        const res = await axiosClient.get(`/Products/${id}`);
        const data = res.data?.data || res.data;
        setProduct(data);
        if (data.categoryId) {
          try {
            const catRes = await axiosClient.get(`/Categories/${data.categoryId}`);
            setCategory(catRes.data?.data || catRes.data);
          } catch { /* ignore */ }
          try {
            const relRes = await axiosClient.get('/Products', { params: { categoryId: data.categoryId } });
            const relData = relRes.data;
            const prods = Array.isArray(relData) ? relData : relData?.data || relData?.items || [];
            setRelatedProducts(prods.filter((p: Product) => p.productId !== data.productId && p.isActive === 'Y').slice(0, 4));
          } catch { /* ignore */ }
        }
      } catch (err) {
        console.error('Fetch product error:', err);
        toast.error('Không tìm thấy sản phẩm!');
      } finally {
        setLoading(false);
      }
    };
    if (id) fetchProduct();
  }, [id]);

  useEffect(() => {
    const fetchReviews = async () => {
      if (!id) return;
      try {
        const res = await axiosClient.get(`/Reviews/product/${id}`);
        const data = res.data?.data;
        if (data) {
          setReviews(data.reviews || []);
          setAvgRating(data.averageRating || 0);
          setTotalReviews(data.totalReviews || 0);
        }
      } catch { /* ignore */ }
    };
    fetchReviews();
  }, [id]);

  const handleAddToCart = () => {
    if (!isAuthenticated) {
      toast.error('Vui lòng đăng nhập trước khi mua hàng!');
      navigate('/customer-login');
      return;
    }
    if (!product) return;
    for (let i = 0; i < quantity; i++) {
      addItem({ productId: product.productId, name: product.name, unitPrice: product.unitPrice, imageUrl: product.imageUrl || '' });
    }
    toast.success(`Đã thêm ${quantity} "${product.name}" vào giỏ hàng!`);
    setQuantity(1);
  };

  const handleSubmitReview = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!isAuthenticated || !user) { toast.error('Vui lòng đăng nhập để đánh giá!'); return; }
    if (!newComment.trim()) { toast.error('Vui lòng nhập nhận xét!'); return; }
    setSubmittingReview(true);
    try {
      await axiosClient.post('/Reviews', { productId: Number(id), userId: user.userId, userName: user.fullName, rating: newRating, comment: newComment.trim() });
      toast.success('Đánh giá thành công!');
      setNewComment(''); setNewRating(5); setShowReviewForm(false);
      const res = await axiosClient.get(`/Reviews/product/${id}`);
      const data = res.data?.data;
      if (data) { setReviews(data.reviews || []); setAvgRating(data.averageRating || 0); setTotalReviews(data.totalReviews || 0); }
    } catch { toast.error('Có lỗi khi gửi đánh giá!'); }
    finally { setSubmittingReview(false); }
  };

  if (loading) return <div className="flex items-center justify-center h-64"><div className="animate-spin h-10 w-10 border-4 border-blue-500 border-t-transparent rounded-full"></div></div>;
  if (!product) return (
    <div className="max-w-3xl mx-auto px-4 py-16 text-center">
      <div className="text-6xl mb-4">😕</div>
      <h2 className="text-2xl font-bold text-gray-800 mb-2">Không tìm thấy sản phẩm</h2>
      <Link to="/products" className="text-blue-600 hover:text-blue-700 font-medium">← Quay lại danh sách</Link>
    </div>
  );

  return (
    <div className="max-w-6xl mx-auto px-4 py-6">
      {/* Breadcrumb */}
      <div className="flex items-center gap-2 text-sm text-gray-500 mb-6">
        <Link to="/" className="hover:text-blue-600">Trang chủ</Link><span>/</span>
        <Link to="/products" className="hover:text-blue-600">Sản phẩm</Link><span>/</span>
        {category && (<><Link to={`/products?category=${category.categoryId}`} className="hover:text-blue-600">{category.name}</Link><span>/</span></>)}
        <span className="text-gray-800">{product.name}</span>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-8 mb-12">
        <div className="bg-white rounded-2xl shadow-sm overflow-hidden">
          <div className="aspect-square bg-gray-100">
            {product.imageUrl ? (
              <img src={product.imageUrl} alt={product.name} className="w-full h-full object-cover" onError={(e) => { (e.target as HTMLImageElement).style.display = 'none'; }} />
            ) : (
              <div className="w-full h-full flex items-center justify-center text-gray-300 text-8xl">📦</div>
            )}
          </div>
        </div>

        <div>
          <h1 className="text-2xl md:text-3xl font-bold text-gray-800 mb-2">{product.name}</h1>
          <p className="text-sm text-gray-500 mb-4">SKU: {product.sku}</p>

          {totalReviews > 0 && (
            <div className="flex items-center gap-2 mb-4">
              <StarRating rating={Math.round(avgRating)} />
              <span className="text-sm text-gray-600">{avgRating}/5 ({totalReviews} đánh giá)</span>
            </div>
          )}

          {category && (
            <div className="mb-4">
              <span className="px-3 py-1 bg-blue-100 text-blue-700 rounded-full text-sm font-medium">{category.name}</span>
            </div>
          )}

          <div className="mb-6">
            {product.isOnSale && product.salePrice ? (
              <div>
                <span className="inline-block px-3 py-1 bg-red-100 text-red-700 rounded-full text-sm font-bold mb-2">🏷️ Giảm {product.discountPct}%</span>
                <div className="flex items-center gap-3">
                  <span className="text-3xl font-bold text-red-500">{formatCurrency(product.salePrice)}</span>
                  <span className="text-lg text-gray-400 line-through">{formatCurrency(product.unitPrice)}</span>
                </div>
              </div>
            ) : (
              <div className="text-3xl font-bold text-blue-600">{formatCurrency(product.unitPrice)}</div>
            )}
          </div>

          {product.description && (
            <div className="mb-6">
              <h3 className="text-sm font-semibold text-gray-700 mb-2">Mô tả:</h3>
              <p className="text-gray-600 leading-relaxed">{product.description}</p>
            </div>
          )}

          <div className="grid grid-cols-2 gap-3 mb-6 text-sm">
            <div className="bg-gray-50 p-3 rounded-lg">
              <span className="text-gray-500">Đơn vị:</span>
              <span className="ml-2 font-medium text-gray-800">{product.unit}</span>
            </div>
            <div className="bg-gray-50 p-3 rounded-lg">
              <span className="text-gray-500">Trạng thái:</span>
              <span className={`ml-2 font-medium ${product.isActive === 'Y' ? 'text-blue-600' : 'text-red-600'}`}>
                {product.isActive === 'Y' ? 'Còn hàng' : 'Hết hàng'}
              </span>
            </div>
          </div>

          {product.isActive === 'Y' && (
            <div className="flex items-center gap-4">
              <div className="flex items-center border rounded-lg">
                <button onClick={() => setQuantity(Math.max(1, quantity - 1))} className="w-10 h-10 flex items-center justify-center hover:bg-gray-100"><HiOutlineMinus size={18} /></button>
                <span className="w-12 text-center font-medium">{quantity}</span>
                <button onClick={() => setQuantity(quantity + 1)} className="w-10 h-10 flex items-center justify-center hover:bg-gray-100"><HiOutlinePlus size={18} /></button>
              </div>
              <button onClick={handleAddToCart} className="flex-1 bg-blue-600 text-white py-3 rounded-lg font-semibold hover:bg-blue-700 transition-colors">+ Thêm vào giỏ hàng</button>
            </div>
          )}
        </div>
      </div>

      {/* Reviews Section */}
      <div className="mb-12">
        <div className="flex items-center justify-between mb-6">
          <h2 className="text-xl font-bold text-gray-800">⭐ Đánh giá sản phẩm {totalReviews > 0 && `(${totalReviews})`}</h2>
          {isAuthenticated && !showReviewForm && (
            <button onClick={() => setShowReviewForm(true)} className="bg-blue-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-blue-700 transition-colors">✍️ Viết đánh giá</button>
          )}
        </div>

        {showReviewForm && isAuthenticated && (
          <form onSubmit={handleSubmitReview} className="bg-white rounded-xl shadow-sm p-6 mb-6 border border-blue-100">
            <h3 className="font-semibold text-gray-800 mb-4">Đánh giá của bạn</h3>
            <div className="mb-4">
              <label className="block text-sm text-gray-600 mb-2">Chất lượng sản phẩm:</label>
              <StarRating rating={newRating} onRate={setNewRating} interactive />
            </div>
            <div className="mb-4">
              <label className="block text-sm text-gray-600 mb-2">Nhận xét:</label>
              <textarea value={newComment} onChange={(e) => setNewComment(e.target.value)} rows={3} className="w-full border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-blue-500 focus:border-transparent outline-none resize-none" placeholder="Chia sẻ trải nghiệm của bạn về sản phẩm này..." />
            </div>
            <div className="flex gap-3">
              <button type="submit" disabled={submittingReview} className="bg-blue-600 text-white px-6 py-2 rounded-lg font-medium hover:bg-blue-700 disabled:opacity-50 transition-colors">{submittingReview ? 'Đang gửi...' : 'Gửi đánh giá'}</button>
              <button type="button" onClick={() => setShowReviewForm(false)} className="bg-gray-200 text-gray-700 px-6 py-2 rounded-lg font-medium hover:bg-gray-300 transition-colors">Hủy</button>
            </div>
          </form>
        )}

        {totalReviews > 0 && (
          <div className="bg-white rounded-xl shadow-sm p-6 mb-6 flex items-center gap-8">
            <div className="text-center">
              <div className="text-4xl font-bold text-gray-800">{avgRating}</div>
              <StarRating rating={Math.round(avgRating)} />
              <div className="text-sm text-gray-500 mt-1">{totalReviews} đánh giá</div>
            </div>
            <div className="flex-1 space-y-1.5">
              {[5, 4, 3, 2, 1].map((star) => {
                const count = reviews.filter((r) => r.rating === star).length;
                const pct = totalReviews > 0 ? (count / totalReviews) * 100 : 0;
                return (
                  <div key={star} className="flex items-center gap-2 text-sm">
                    <span className="w-8 text-gray-600">{star} ⭐</span>
                    <div className="flex-1 bg-gray-200 rounded-full h-2.5">
                      <div className="bg-yellow-400 h-2.5 rounded-full transition-all" style={{ width: `${pct}%` }} />
                    </div>
                    <span className="w-8 text-gray-500 text-right">{count}</span>
                  </div>
                );
              })}
            </div>
          </div>
        )}

        {reviews.length > 0 ? (
          <div className="space-y-4">
            {reviews.map((review) => (
              <div key={review.reviewId} className="bg-white rounded-xl shadow-sm p-5 border border-gray-100">
                <div className="flex items-center justify-between mb-2">
                  <div className="flex items-center gap-3">
                    <div className="w-10 h-10 bg-blue-100 rounded-full flex items-center justify-center text-blue-600 font-bold">{review.userName?.charAt(0)?.toUpperCase() || 'K'}</div>
                    <div>
                      <p className="font-semibold text-gray-800">{review.userName}</p>
                      <StarRating rating={review.rating} />
                    </div>
                  </div>
                  <span className="text-xs text-gray-400">{new Date(review.createdAt).toLocaleDateString('vi-VN')}</span>
                </div>
                <p className="text-gray-600 mt-2 leading-relaxed">{review.comment}</p>
              </div>
            ))}
          </div>
        ) : (
          <div className="bg-white rounded-xl shadow-sm p-8 text-center">
            <div className="text-4xl mb-2">💬</div>
            <p className="text-gray-500">Chưa có đánh giá nào. Hãy là người đầu tiên đánh giá sản phẩm này!</p>
          </div>
        )}
      </div>

      {/* Related Products */}
      {relatedProducts.length > 0 && (
        <div>
          <h2 className="text-xl font-bold text-gray-800 mb-4">📦 Sản phẩm liên quan</h2>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            {relatedProducts.map((p) => (
              <Link key={p.productId} to={`/products/${p.productId}`} className="bg-white rounded-xl shadow-sm overflow-hidden hover:shadow-md transition-shadow">
                <div className="aspect-square bg-gray-100">
                  {p.imageUrl ? (
                    <img src={p.imageUrl} alt={p.name} className="w-full h-full object-cover" onError={(e) => { (e.target as HTMLImageElement).style.display = 'none'; }} />
                  ) : (
                    <div className="w-full h-full flex items-center justify-center text-gray-300 text-3xl">📦</div>
                  )}
                </div>
                <div className="p-3">
                  <h3 className="text-sm font-medium text-gray-800 line-clamp-2">{p.name}</h3>
                  <p className="text-lg font-bold text-blue-600 mt-1">{formatCurrency(p.unitPrice)}</p>
                </div>
              </Link>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}
