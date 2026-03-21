const API_BASE_URL = 'http://localhost:5106/api';
let authToken = localStorage.getItem('authToken') || null;

const API = {

  getCurrentUserId() {
    const user = JSON.parse(localStorage.getItem('currentUser'));
    return user?.id;
  },

  async register(userData) {
    const response = await fetch(`${API_BASE_URL}/auth/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(userData)
    });
    const data = await response.json();
    if (response.ok) {
      authToken = data.token;
      localStorage.setItem('authToken', data.token);
      localStorage.setItem('currentUser', JSON.stringify(data));
      return { success: true, data };
    }
    return { success: false, error: data.message || 'Registration failed' };
  },

  async login(username, password) {
    const response = await fetch(`${API_BASE_URL}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password })
    });
    const data = await response.json();
    if (response.ok) {
      authToken = data.token;
      localStorage.setItem('authToken', data.token);
      localStorage.setItem('currentUser', JSON.stringify(data));
      return { success: true, data };
    }
    return { success: false, error: data.message || 'Login failed' };
  },

  async getCategories() {
    // const response = await fetch(`${API_BASE_URL}/categories`, {
    //   method: 'GET',
    //   headers: this.getHeaders()
    // });
    // if (response.ok) return await response.json();
    // return [];
    const userId = this.getCurrentUserId();

    const response = await fetch(`${API_BASE_URL}/categories?userId=${userId}`, {
      method: 'GET',
      headers: this.getHeaders()
    });

    if (response.ok) return await response.json();
    return [];
  },

  async createCategory(name, color) {
    try {
      const user = JSON.parse(localStorage.getItem('currentUser'));

      const response = await fetch(`${API_BASE_URL}/categories`, {
        method: 'POST',
        headers: this.getHeaders(),
        body: JSON.stringify({ 
          Name: name, 
          Color: color, 
          UserId: user.id 
        })
      });
      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Failed to create category');
      }
      return await response.json();
    } catch (error) {
      console.error('Error creating category:', error);
      throw error;
    }
  },

  async updateCategory(id, name, color) {
    try {
      const response = await fetch(`${API_BASE_URL}/categories/${id}`, {
        method: 'PUT',
        headers: this.getHeaders(),
        body: JSON.stringify({ name, color })
      });
      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Failed to update category');
      }
      return await response.json();
    } catch (error) {
      console.error('Error updating category:', error);
      throw error;
    }
  },

  async deleteCategory(id) {
    try {
      const response = await fetch(`${API_BASE_URL}/categories/${id}`, {
        method: 'DELETE',
        headers: this.getHeaders()
      });
      if (!response.ok) {
        throw new Error('Failed to delete category');
      }
      return true;
    } catch (error) {
      console.error('Error deleting category:', error);
      throw error;
    }
  },

  async getSubjects() {
    // const response = await fetch(`${API_BASE_URL}/subjects`, {
    //   method: 'GET',
    //   headers: this.getHeaders()
    // });
    // if (response.ok) return await response.json();
    // return [];
    const userId = this.getCurrentUserId();

    const response = await fetch(`${API_BASE_URL}/subjects?userId=${userId}`, {
      method: 'GET',
      headers: this.getHeaders()
    });

    if (response.ok) return await response.json();
    return [];
  },

  async createSubject(name, categoryId) {
    try {
      const response = await fetch(`${API_BASE_URL}/subjects`, {
        method: 'POST',
        headers: this.getHeaders(),
        body: JSON.stringify({ name, categoryId })
      });
      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Failed to create subject');
      }
      return await response.json();
    } catch (error) {
      console.error('Error creating subject:', error);
      throw error;
    }
  },

  async updateSubject(id, name) {
    try {
      const response = await fetch(`${API_BASE_URL}/subjects/${id}`, {
        method: 'PUT',
        headers: this.getHeaders(),
        body: JSON.stringify({ name })
      });
      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Failed to update subject');
      }
      return await response.json();
    } catch (error) {
      console.error('Error updating subject:', error);
      throw error;
    }
  },

  async deleteSubject(id) {
    try {
      const response = await fetch(`${API_BASE_URL}/subjects/${id}`, {
        method: 'DELETE',
        headers: this.getHeaders()
      });
      if (!response.ok) {
        throw new Error('Failed to delete subject');
      }
      return true;
    } catch (error) {
      console.error('Error deleting subject:', error);
      throw error;
    }
  },

  async getTasksBySubject(subjectId) {
    const response = await fetch(`${API_BASE_URL}/tasks/subject/${subjectId}`, {
      method: 'GET',
      headers: this.getHeaders()
    });
    if (response.ok) return await response.json();
    return [];
  },

  async getTask(id) {
    try {
      const response = await fetch(`${API_BASE_URL}/tasks/${id}`, {
        method: 'GET',
        headers: this.getHeaders()
      });
      if (response.ok) return await response.json();
      throw new Error('Task not found');
    } catch (error) {
      console.error('Error fetching task:', error);
      throw error;
    }
  },

  async createTask(title, description, subjectId, deadline) {
    try {
      const response = await fetch(`${API_BASE_URL}/tasks`, {
        method: 'POST',
        headers: this.getHeaders(),
        body: JSON.stringify({ title, description, subjectId, deadline })
      });
      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Failed to create task');
      }
      return await response.json();
    } catch (error) {
      console.error('Error creating task:', error);
      throw error;
    }
  },

  async updateTask(id, taskData) {
    try {
      const response = await fetch(`${API_BASE_URL}/tasks/${id}`, {
        method: 'PUT',
        headers: this.getHeaders(),
        body: JSON.stringify(taskData)
      });
      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Failed to update task');
      }
      return await response.json();
    } catch (error) {
      console.error('Error updating task:', error);
      throw error;
    }
  },

  async deleteTask(id) {
    try {
      const response = await fetch(`${API_BASE_URL}/tasks/${id}`, {
        method: 'DELETE',
        headers: this.getHeaders()
      });
      if (!response.ok) {
        throw new Error('Failed to delete task');
      }
      return true;
    } catch (error) {
      console.error('Error deleting task:', error);
      throw error;
    }
  },

  async updateProfile(firstName, lastName, username) {
    try {
      const currentUser = JSON.parse(localStorage.getItem('currentUser'));
      const response = await fetch(`${API_BASE_URL}/users/${currentUser.id}`, {
        method: 'PUT',
        headers: this.getHeaders(),
        body: JSON.stringify({ firstName, lastName, username })
      });
      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Failed to update profile');
      }
      const updatedUser = await response.json();
      // Update localStorage sa novim podacima
      localStorage.setItem('currentUser', JSON.stringify(updatedUser));
      return updatedUser;
    } catch (error) {
      console.error('Error updating profile:', error);
      throw error;
    }
  },

  getHeaders() {
    const headers = { 'Content-Type': 'application/json' };
    if (authToken) headers['Authorization'] = `Bearer ${authToken}`;
    return headers;
  },

  logout() {
    authToken = null;
    localStorage.removeItem('authToken');
    localStorage.removeItem('currentUser');
  }
};