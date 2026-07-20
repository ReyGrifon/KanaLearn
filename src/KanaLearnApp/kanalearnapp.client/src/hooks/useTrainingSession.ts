import { useState, useCallback } from 'react';
import { KanaType, KanaGroup, type KanaTraining } from '../types/Kana';
import { type AnswerResult } from '../types/Training';
import { getKanaByFilter } from '../api/KanaApi';
import { checkAnswer } from '../api/TrainingApi';
import { shuffle } from '../utils/shuffle';

type SessionPhase = 'setup' | 'loading' | 'playing' | 'checking' | 'finished';

interface SessionScore {
    correct: number;
    incorrect: number;
}

export function useTrainingSession() {
    const [phase, setPhase] = useState<SessionPhase>('setup');
    const [selectedTypes, setSelectedTypes] = useState<typeof KanaType[]>([]);
    const [selectedGroups, setSelectedGroups] = useState<typeof KanaGroup[]>([]);
    const [queue, setQueue] = useState<KanaTraining[]>([]);
    const [currentIndex, setCurrentIndex] = useState(0);
    const [lastResult, setLastResult] = useState<AnswerResult | null>(null);
    const [score, setScore] = useState<SessionScore>({ correct: 0, incorrect: 0 });
    const [error, setError] = useState<string | null>(null);

    const toggleType = useCallback((type: typeof KanaType) => {
        setSelectedTypes(prev =>
            prev.includes(type) ? prev.filter(t => t !== type) : [...prev, type]
        );
    }, []);

    const toggleGroup = useCallback((group: typeof KanaGroup) => {
        setSelectedGroups(prev =>
            prev.includes(group) ? prev.filter(g => g !== group) : [...prev, group]
        );
    }, []);

    const startSession = useCallback(async () => {
        if (selectedTypes.length === 0 || selectedGroups.length === 0) {
            setError('Выберите хотя бы один тип и одну группу');
            return;
        }
        setError(null);
        setPhase('loading');
        try {
            const kana = await getKanaByFilter(selectedTypes, selectedGroups);
            if (kana.length === 0) {
                setError('Для выбранных фильтров кан не найдено');
                setPhase('setup');
                return;
            }
            setQueue(shuffle(kana));
            setCurrentIndex(0);
            setLastResult(null);
            setScore({ correct: 0, incorrect: 0 });
            setPhase('playing');
        } catch (e) {
            setError(e instanceof Error ? e.message : 'Не удалось загрузить каны');
            setPhase('setup');
        }
    }, [selectedTypes, selectedGroups]);

    const submitAnswer = useCallback(async (userAnswer: string) => {
        const current = queue[currentIndex];
        if (!current || !userAnswer.trim()) return;

        setPhase('checking');
        try {
            const result = await checkAnswer({ kanaId: current.id, Answer: userAnswer.trim() });
            setLastResult(result);
            setScore(prev => ({
                correct: prev.correct + (result.isCorrect ? 1 : 0),
                incorrect: prev.incorrect + (result.isCorrect ? 0 : 1),
            }));
        } catch (e) {
            setError(e instanceof Error ? e.message : 'Ошибка проверки ответа');
            setPhase('playing');
        }
    }, [queue, currentIndex]);

    const nextKana = useCallback(() => {
        setLastResult(null);
        if (currentIndex + 1 >= queue.length) {
            setPhase('finished');
        } else {
            setCurrentIndex(prev => prev + 1);
            setPhase('playing');
        }
    }, [currentIndex, queue.length]);

    const stopSession = useCallback(() => {
        setPhase('finished');
    }, []);

    const restart = useCallback(() => {
        setPhase('setup');
        setQueue([]);
        setCurrentIndex(0);
        setLastResult(null);
        setScore({ correct: 0, incorrect: 0 });
        setError(null);
    }, []);

    return {
        phase,
        selectedTypes,
        selectedGroups,
        queue,
        currentIndex,
        currentKana: queue[currentIndex] ?? null,
        lastResult,
        score,
        error,
        toggleType,
        toggleGroup,
        startSession,
        submitAnswer,
        nextKana,
        stopSession,
        restart,
    };
}