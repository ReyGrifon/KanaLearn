export interface KanaTraining {
    id: number;
    character: string;
}
export const KanaType = {
    Hiragana: 'Hiragana',
    Katakana: 'Katakana'
} as const;

export const KanaGroup = {
    A: 'A',
    K: "K",
    S: 'S',
    T: 'T',
    N: 'N',
    H: 'H',
    M: 'M',
    Y: 'Y',
    R: 'R',
    W: 'W'
} as const;