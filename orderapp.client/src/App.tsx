import { useState } from 'react';
import type { FormEvent } from 'react';
import './App.css';

// Shape of the JSON the API returns. Like a C# DTO/record.
interface ApiResponse {
    message?: string;
    summary?: string;
    error?: string;
}

interface LookupResult {
    ok: boolean;
    text: string;
}

// Component 1: place an order
function PlaceOrderForm() {
    const [email, setEmail] = useState<string>('');
    const [message, setMessage] = useState<string>('');
    const [loading, setLoading] = useState<boolean>(false);

    async function handleSubmit(e: FormEvent<HTMLFormElement>) {
        e.preventDefault();
        setLoading(true);
        setMessage('');
        try {
            const response = await fetch('/api/orders', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email }),
            });
            const data: ApiResponse = await response.json();
            setMessage(response.ok ? `Success: ${data.message}` : `Error: ${data.error}`);
        } catch {
            setMessage('Could not reach the server.');
        } finally {
            setLoading(false);
        }
    }

    return (
        <section>
            <h2>Place an order</h2>
            <form onSubmit={handleSubmit}>
                <input
                    type="text"
                    placeholder="Customer email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                />
                <button type="submit" disabled={loading}>
                    {loading ? 'Sending...' : 'Place order'}
                </button>
            </form>
            {message && <p>{message}</p>}
        </section>
    );
}

// Component 2: look up an order
function OrderLookup() {
    const [id, setId] = useState<string>('1');
    const [result, setResult] = useState<LookupResult | null>(null);
    const [loading, setLoading] = useState<boolean>(false);

    async function handleLookup() {
        setLoading(true);
        setResult(null);
        try {
            const response = await fetch(`/api/orders/${id}`);
            const data: ApiResponse = await response.json();
            setResult({
                ok: response.ok,
                text: (response.ok ? data.summary : data.error) ?? 'Unknown response',
            });
        } catch {
            setResult({ ok: false, text: 'Could not reach the server.' });
        } finally {
            setLoading(false);
        }
    }

    return (
        <section>
            <h2>Look up an order</h2>
            <input
                type="number"
                value={id}
                onChange={(e) => setId(e.target.value)}
            />
            <button onClick={handleLookup} disabled={loading}>
                {loading ? 'Loading...' : 'Look up'}
            </button>
            {result && (
                <p style={{ color: result.ok ? 'green' : 'crimson' }}>{result.text}</p>
            )}
        </section>
    );
}

function App() {
    return (
        <div style={{ maxWidth: 480, margin: '40px auto', fontFamily: 'sans-serif' }}>
            <h1>Order App</h1>
            <PlaceOrderForm />
            <OrderLookup />
        </div>
    );
}

export default App;