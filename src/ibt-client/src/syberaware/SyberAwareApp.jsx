// ============================================================
//  SyberAwareApp.jsx — game root (client-side stage switching)
//  Mounted at "/" by src/App.tsx
// ============================================================
import React from 'react';
import { GameProvider, useGame } from './context/GameContext';
import StatsHeader   from './components/StatsHeader';
import WelcomeScreen  from './screens/WelcomeScreen';
import PreTestScreen  from './screens/PreTestScreen';
import QuestScreen    from './screens/QuestScreen';
import PostTestScreen from './screens/PostTestScreen';
import DashboardScreen from './screens/DashboardScreen';
import { ScenariosProvider } from './context/ScenariosContext';

function AppRouter() {
  const { state } = useGame();

  const showHeader = state.stage >= 1;

  return (
    <div className="app-shell">
      {showHeader && <StatsHeader />}

      {/* Screen routing by stage */}
      {state.stage === 0 && <WelcomeScreen key={state.sessionNumber} />}
      {state.stage === 1 && <PreTestScreen key={state.sessionNumber} />}
      {state.stage === 2 && <QuestScreen key={state.sessionNumber} />}
      {state.stage === 3 && <PostTestScreen key={state.sessionNumber} />}
      {state.stage === 4 && <DashboardScreen key={state.sessionNumber} />}
    </div>
  );
}

export default function SyberAwareApp() {
  return (
    <GameProvider>
      {/* Questions are loaded from GET /api/scenarios before the game starts */}
      <ScenariosProvider>
        <AppRouter />
      </ScenariosProvider>
    </GameProvider>
  );
}
