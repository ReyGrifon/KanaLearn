
export interface AnswerRequest {
    kanaId: number;
    userAnswer: string;
}

export interface AnswerResult {
    isCorrect: boolean;
    correctAnswer: string;
}