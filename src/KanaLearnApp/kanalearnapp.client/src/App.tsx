import { useEffect, useState } from 'react';
import { getAllKana } from './api/KanaApi';
import type { Kana } from './types/Kana';

function App() {
    const [kana, setKana] = useState<Kana[]>([]);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        getAllKana()
            .then((data) => {
                if (!Array.isArray(data)) {
                    throw new Error('Expected array, got: ' + JSON.stringify(data));
                }
                setKana(data);
            })
            .catch((err) => setError(err.message));
    }, []);

    if (error) return <div>Error: {error}</div>;

    return (
        <div>
            <h1>Kana count: {kana.length}</h1>
            <pre>{JSON.stringify(kana.slice(0, 3), null, 2)}</pre>
        </div>
    );
}

export default App;