import api from './api';

// Test if backend is reachable
async function testConnection() {
  try {
    console.log('Testing connection to:', api.defaults.baseURL);
    
    // Test with a simple fetch first
    const response = await fetch(api.defaults.baseURL + '/swagger');
    console.log('Fetch test status:', response.status);
    
    // Test with axios
    const axiosResponse = await api.get('/swagger');
    console.log('Axios test successful:', axiosResponse.status);
    
    return true;
  } catch (error) {
    console.error('Connection test failed:', error);
    return false;
  }
}

// Run the test
testConnection().then(success => {
  console.log('Connection test:', success ? '✅ SUCCESS' : '❌ FAILED');
});