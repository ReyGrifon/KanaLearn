import { apiFetch } from './Client';
import { type Kana, KanaType, KanaGroup } from '../types/Kana';

export function getAllKana(): Promise<Kana[]> {
    return apiFetch('/Kana');
}

export function getKanaByFilter(type: typeof KanaType, group: typeof KanaGroup): Promise<Kana[]> {
    return apiFetch(`/Kana/filter?type=${type}&group=${group}`);
}

export async function getKanaByGroups(type: typeof KanaType, groups: typeof KanaGroup[]): Promise<Kana[]> {
    const results = await Promise.all(
        groups.map(group => getKanaByFilter(type, group))
    );
    return results.flat();
}