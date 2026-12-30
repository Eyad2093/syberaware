// ============================================================
//  Stage 3 — Post-Test (POST-CHECK)
// ============================================================
import React from 'react';
import TestCard from '../components/ScenarioCard';
import { useGame } from '../context/GameContext';
import { useScenarios } from '../context/ScenariosContext';

export default function PostTestScreen() {
  const { dispatch } = useGame();
  const { postTest } = useScenarios();
  return (
    <TestCard
      mainId="posttest-screen"
      idPrefix="posttest"
      title="POST-CHECK"
      subtitle="VERIFY YOUR CYBER SKILLS"
      scenarios={postTest}
      onFinish={payload => dispatch({ type: 'FINISH_POSTTEST', payload })}
    />
  );
}
