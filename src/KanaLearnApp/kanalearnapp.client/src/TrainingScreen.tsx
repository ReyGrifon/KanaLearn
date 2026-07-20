import { useState, useRef, useEffect } from 'react';
import { type KanaTraining } from './types/Kana';
import { type AnswerResult } from './types/Training';

interface TrainingScreenProps {
    currentKana: KanaTraining | null;
    phase: 'playing' | 'checking';
    lastResult: AnswerResult | null;
    score: { correct: number; incorrect: number };
    onSubmit: (answer: string) => void;
    onNext: () => void;
    onStop: () => void;
}

export function TrainingScreen({
    currentKana,
    phase,
    lastResult,
    score,
    onSubmit,
    onNext,
    onStop,
}: TrainingScreenProps) {
    const [answer, setAnswer] = useState('');
    const inputRef = useRef<HTMLInputElement>(null);

    useEffect(() => {
        inputRef.current?.focus();
    }, [currentKana]);
    function handleNext() {
        setAnswer('');
        onNext();
    }
    function handleKeyDown(e: React.KeyboardEvent<HTMLInputElement>) {
        if (e.key !== 'Enter') return;

        if (lastResult) {
            setAnswer('');
            onNext();
        } else if (phase === 'playing' && answer.trim()) {
            onSubmit(answer);
        }
    }

    if (!currentKana) return null;

    return (
        <div>
            <p>
                Правильно: {score.correct} · Неправильно: {score.incorrect}
            </p>

            <h1 style={{ fontSize: '4rem' }}>{currentKana.character}</h1>

            <input
                ref={inputRef}
                type="text"
                value={answer}
                onChange={(e) => setAnswer(e.target.value)}
                onKeyDown={handleKeyDown}
                disabled={phase === 'checking' || !!lastResult}
                placeholder="romaji"
                autoComplete="off"
            />

            {!lastResult && (
                <button
                    onClick={() => answer.trim() && onSubmit(answer)}
                    disabled={phase === 'checking' || !answer.trim()}
                >
                    Проверить
                </button>
            )}

            {lastResult && (
                <>
                    <p style={{ color: lastResult.isCorrect ? 'green' : 'red' }}>
                        {lastResult.isCorrect
                            ? 'Верно!'
                            : `Неверно. Правильный ответ: ${lastResult.correctAnswer}`}
                    </p>
                    <button onClick={handleNext}>Далее</button>
                </>
            )}

            <button onClick={onStop}>Закончить тренировку</button>
        </div>
    );
}