const API_BASE_URL = 'https://localhost:7210';

export const cartApi = {
  // 1. SUBMIT CHECKOUT / CREATE ORDER
  checkout: async (orderData) => {
    const response = await fetch(`${API_BASE_URL}/api/cart/checkout`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(orderData),
    });
    if (!response.ok) throw new Error('Failed to complete checkout');
    return response.json();
  }
};