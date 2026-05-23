const API_BASE_URL = 'https://localhost:7029';

export const productApi = {
  // 1. GET ALL PRODUCTS
  getAllProducts: async () => {
    const response = await fetch(`${API_BASE_URL}/api/products`);
    if (!response.ok) throw new Error('Failed to fetch products');
    return response.json();
  },

  // 2. GET SINGLE PRODUCT
  getProductById: async (id) => {
    const response = await fetch(`${API_BASE_URL}/api/products/${id}`);
    if (!response.ok) throw new Error(`Failed to fetch product with id: ${id}`);
    return response.json();
  },

  // 3. CREATE NEW PRODUCT
  createProduct: async (productData) => {
    const response = await fetch(`${API_BASE_URL}/api/products`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(productData),
    });
    if (!response.ok) throw new Error('Failed to create product');
    return response.json();
  },

  // 4. UPDATE PRODUCT
  updateProduct: async (id, productData) => {
    const response = await fetch(`${API_BASE_URL}/api/products/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(productData),
    });
    if (!response.ok) throw new Error(`Failed to update product with id: ${id}`);
    return response.status === 204 ? null : response.json();
  },

  // 5. DELETE PRODUCT
  deleteProduct: async (id) => {
    const response = await fetch(`${API_BASE_URL}/api/products/${id}`, {
      method: 'DELETE',
    });
    if (!response.ok) throw new Error(`Failed to delete product with id: ${id}`);
    return true;
  }
};