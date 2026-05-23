const API_BASE_URL = 'https://localhost:7164';

export const galleryApi = {
  // 1. GET ALL GALLERY ITEMS
  getAllGallery: async () => {
    const response = await fetch(`${API_BASE_URL}/api/gallery`);
    if (!response.ok) throw new Error('Failed to fetch gallery items');
    return response.json();
  },

  // 2. GET SINGLE GALLERY ITEM
  getGalleryById: async (id) => {
    const response = await fetch(`${API_BASE_URL}/api/gallery/${id}`);
    if (!response.ok) throw new Error(`Failed to fetch gallery item with id: ${id}`);
    return response.json();
  },

  // 3. CREATE NEW GALLERY ITEM
  createGalleryItem: async (itemData) => {
    const response = await fetch(`${API_BASE_URL}/api/gallery`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(itemData),
    });
    if (!response.ok) throw new Error('Failed to create gallery item');
    return response.json();
  },

  // 4. UPDATE GALLERY ITEM
  updateGalleryItem: async (id, itemData) => {
    const response = await fetch(`${API_BASE_URL}/api/gallery/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(itemData),
    });
    if (!response.ok) throw new Error(`Failed to update gallery item with id: ${id}`);
    return response.status === 204 ? null : response.json();
  },

  // 5. DELETE GALLERY ITEM
  deleteGalleryItem: async (id) => {
    const response = await fetch(`${API_BASE_URL}/api/gallery/${id}`, {
      method: 'DELETE',
    });
    if (!response.ok) throw new Error(`Failed to delete gallery item with id: ${id}`);
    return true;
  }
};