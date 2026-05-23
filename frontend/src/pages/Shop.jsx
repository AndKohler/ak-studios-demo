import { useState, useEffect } from 'react';
import { ProductCard } from '../components/ProductCard';
import { productApi } from '../api/productApi.js';
import './styling/Shop.css';

export const Shop = ({ cart = [], onAddToCart }) => {
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const loadProducts = async () => {
      try {
        setLoading(true);
        const data = await productApi.getAllProducts();
        setProducts(data);
      } catch (err) {
        console.error("Error loading products from backend:", err);
        setError("Failed to load products. Make sure the backend microservice is running!");
      } finally {
        setLoading(false);
      }
    };

    loadProducts();
  }, []);

  return (
    <div className="shop-container">
      <div className="demo-banner">
        <span className="status-dot-wrapper">
          <span className="status-dot-ping"></span>
          <span className="status-dot-core"></span>
        </span>
        <span className="demo-text">Demo Site only.</span>
      </div>

      <header className="shop-header">
        <h1 className="shop-title-hero">
          Fully painted miniatures & scale models. 
        </h1>
        <p className="shop-subtitle-hero">
          Completely finished and ready to ship out right away.
        </p>
      </header>

      {loading && <div className="shop-message">Loading your masterpieces...</div>}
      {error && <div className="shop-message shop-error">{error}</div>}

      {!loading && !error && (
        <main className="shop-grid">
          {products.map(product => {
            const cartItem = cart.find(item => item.id === product.id);
            const cartQuantity = cartItem ? cartItem.quantity : 0;

            return (
              <ProductCard 
                key={product.id} 
                product={product} 
                cartQuantity={cartQuantity}
                onAddToCart={onAddToCart} 
              />
            );
          })}
        </main>
      )}
    </div>
  );
};