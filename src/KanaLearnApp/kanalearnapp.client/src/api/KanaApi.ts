import { apiFetch, buildQuery } from './Client';
import { type KanaTraining, KanaType, KanaGroup } from '../types/Kana';

export function getAllKana(): Promise<KanaTraining[]> {
    return apiFetch('/Kana');
}

export function getKanaByFilter(
    types: typeof KanaType[],
    groups: typeof KanaGroup[]
): Promise<KanaTraining[]> {
    const query = buildQuery({ type: types, group: groups });
    return apiFetch(`/Kana/filter?${query}`);
}