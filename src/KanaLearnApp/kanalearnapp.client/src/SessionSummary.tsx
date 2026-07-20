interface SessionSummaryProps {
    score: { correct: number; incorrect: number };
    onRestart: () => void;
}

export function SessionSummary({ score, onRestart }: SessionSummaryProps) {
    const total = score.correct + score.incorrect;
    const percent = total > 0 ? Math.round((score.correct / total) * 100) : 0;

    return (
        <div>
            <h2>Сессия завершена</h2>
            <p>Правильно: {score.correct}</p>
            <p>Неправильно: {score.incorrect}</p>
            <p>Точность: {percent}%</p>
            <button onClick={onRestart}>Начать заново</button>
        </div>
    );
}