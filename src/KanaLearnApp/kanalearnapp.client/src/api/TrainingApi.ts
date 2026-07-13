import { apiFetch } from './Client';
import type { AnswerRequest, AnswerResult } from '../types/Training';

export function checkAnswer(request: AnswerRequest): Promise<AnswerResult> {
    return apiFetch('/Training/answer', {
        method: 'POST',
        body: JSON.stringify(request),
    });
}