import { useTrainingSession } from './hooks/useTrainingSession';
import { SetupScreen } from './SetupScreen';
import { TrainingScreen } from './TrainingScreen';
import { SessionSummary } from './SessionSummary';

function App() {
    const session = useTrainingSession();

    if (session.phase === 'setup' || session.phase === 'loading') {
        return (
            <SetupScreen
                selectedTypes={session.selectedTypes}
                selectedGroups={session.selectedGroups}
                error={session.error}
                onToggleType={session.toggleType}
                onToggleGroup={session.toggleGroup}
                onStart={session.startSession}
            />
        );
    }

    if (session.phase === 'playing' || session.phase === 'checking') {
        return (
            <TrainingScreen
                currentKana={session.currentKana}
                phase={session.phase}
                lastResult={session.lastResult}
                score={session.score}
                onSubmit={session.submitAnswer}
                onNext={session.nextKana}
                onStop={session.stopSession}
            />
        );
    }

    return <SessionSummary score={session.score} onRestart={session.restart} />;
}

export default App;