
export interface AnswerRequest {
    kanaId: number;
    Answer: string;
}

export interface AnswerResult {
    isCorrect: boolean;
    correctAnswer: string;
}