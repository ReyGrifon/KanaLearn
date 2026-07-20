import { KanaType, KanaGroup } from './types/Kana';

const HIRAGANA_KATAKANA_GROUPS: typeof KanaGroup[] = [
    'A', 'K', 'S', 'T', 'N', 'H', 'M', 'Y', 'R', 'W',
];
interface SetupScreenProps {
    selectedTypes: typeof KanaType[];
    selectedGroups: typeof KanaGroup[];
    error: string | null;
    onToggleType: (type: typeof KanaType) => void;
    onToggleGroup: (group: typeof KanaGroup) => void;
    onStart: () => void;
}

export function SetupScreen({
    selectedTypes,
    selectedGroups,
    error,
    onToggleType,
    onToggleGroup,
    onStart,
}: SetupScreenProps) {
    return (
        <div>
            <h2>Настройка тренировки</h2>

            <section>
                <h3>Тип каны</h3>
                <label>
                    <input
                        type="checkbox"
                        checked={selectedTypes.includes(KanaType.Hiragana)}
                        onChange={() => onToggleType(KanaType.Hiragana)}
                    />
                    Хирагана
                </label>
                <label>
                    <input
                        type="checkbox"
                        checked={selectedTypes.includes(KanaType.Katakana)}
                        onChange={() => onToggleType(KanaType.Katakana)}
                    />
                    Катакана
                </label>
            </section>

            <section>
                <h3>Группы (строки)</h3>
                {HIRAGANA_KATAKANA_GROUPS.map(group => (
                    <label key={group} style={{ display: 'block' }}>
                        <input
                            type="checkbox"
                            checked={selectedGroups.includes(group)}
                            onChange={() => onToggleGroup(group)}
                        />
                        {group}
                    </label>
                ))}
            </section>

            {error && <p style={{ color: 'red' }}>{error}</p>}

            <button onClick={onStart}>Начать тренировку</button>
        </div>
    );
}