import { useEffect, useState } from 'react';
import './App.css';

interface Forecast {
    date: string;
    temperatureC: number;
    temperatureF: number;
    summary: string;
}

function App() {

    return (
        <div>
            <h1 id="tableLabel">Сайт для изучения японского языка</h1>

        </div>
    );
}

export default App;