// ============================================================
//  Stage 1 — Pre-Test (DIAGNOSTIC)
// ============================================================
import React from 'react';
import TestCard from '../components/ScenarioCard';
import { useGame } from '../context/GameContext';
import { useScenarios } from '../context/ScenariosContext';

export default function PreTestScreen() {
  const { dispatch } = useGame();
  const { preTest } = useScenarios();
  return (
    <TestCard
      mainId="pretest-screen"
      idPrefix="pretest"
      title="DIAGNOSTIC"
      subtitle="VARIANT // BASELINE"
      scenarios={preTest}
      onFinish={payload => dispatch({ type: 'FINISH_PRETEST', payload })}
    />
  );
}
