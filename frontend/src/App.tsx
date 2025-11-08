import { useEffect, useState } from 'react';
import { api } from './api';

interface Product {
  id: number;
  name: string;
  price: number;
}

function App() {
  const [products, setProducts] = useState<Product[]>([]);

  useEffect(() => {
    api.get<{ id: number; name: string; price: number }[]>('/products')
      .then(({ data }) => setProducts(data))
      .catch((e) => console.error('API error:', e));
  }, []);


  return (
    <main style={{ padding: 20 }}>
      <h1>Products</h1>
      <ul>
        {products.map(p => (
          <li key={p.id}>{p.name} — {p.price} zł</li>
        ))}
      </ul>
    </main>
  );
}

export default App;
