// ============================================================
//  SyberAware — Scenarios from the API
//  Loads a fresh dynamic set from GET /api/scenarios on start
//  and on every RESTART SESSION (tracking up to 4 prior sessions
//  so all 5 batches / 60 scenarios rotate with zero repeats).
// ============================================================
import React, { createContext, useContext, useRef } from 'react';
import { useQuery } from '@tanstack/react-query';
import { api } from '../../lib/api';
import { useGame } from './GameContext';

const ScenariosContext = createContext(null);
const HISTORY_KEY = 'syberaware_recent_sessions';
const MAX_HISTORY = 4; // remembers 4 prior sessions so all 5 batches cycle cleanly

function loadRecentSessions() {
  try {
    const raw = sessionStorage.getItem(HISTORY_KEY);
    const parsed = raw ? JSON.parse(raw) : [];
    return Array.isArray(parsed) ? parsed.slice(0, MAX_HISTORY) : [];
  } catch {
    return [];
  }
}

function saveRecentSessions(history) {
  try {
    sessionStorage.setItem(HISTORY_KEY, JSON.stringify(history.slice(0, MAX_HISTORY)));
  } catch {
    // Ignore storage errors in private/restricted tablet browsers
  }
}

function extractScenarioIds(data) {
  return [
    ...(data?.preTest ?? []),
    ...(data?.quest ?? []),
    ...(data?.postTest ?? []),
  ].map(s => s.id);
}

export function ScenariosProvider({ children }) {
  const { state } = useGame();
  const { sessionNumber } = state;

  // Keeps the last 4 sessions [{ sessionId, ids }] so restarts and page reloads
  // rotate through all 5 batches (60 scenarios) with zero repeats.
  const historyRef = useRef(null);
  if (historyRef.current === null) {
    historyRef.current = loadRecentSessions();
  }

  const { data, isPending, isError, isFetching, refetch } = useQuery({
    queryKey: ['scenarios', sessionNumber],
    queryFn: async () => {
      const history = historyRef.current ?? [];
      const params = {};
      if (history[0]?.ids?.length) {
        params.exclude = history[0].ids.join(',');
      }
      if (history.length > 1) {
        const olderIds = [...new Set(history.slice(1).flatMap(h => h?.ids ?? []))];
        if (olderIds.length) params.recent = olderIds.join(',');
      }

      const response = await api.get('/scenarios', { params });
      const payload = response.data;

      const ids = extractScenarioIds(payload);
      if (ids.length > 0 && history[0]?.sessionId !== payload.sessionId) {
        const nextHistory = [{ sessionId: payload.sessionId, ids }, ...history].slice(0, MAX_HISTORY);
        historyRef.current = nextHistory;
        saveRecentSessions(nextHistory);
      }

      return payload;
    },
    staleTime: Infinity,
    gcTime: 0,
    refetchOnWindowFocus: false,
    retry: 2,
  });

  if (isPending && !isError) {
    return (
      <main className="stage" id="scenarios-loading" aria-busy="true">
        <h1 className="pixel-title">LOADING...</h1>
        <p className="page-subtitle">GETTING YOUR MISSIONS READY</p>
      </main>
    );
  }

  if (isError || !data) {
    return (
      <main className="stage" id="scenarios-error" role="alert">
        <h1 className="pixel-title">COULD NOT LOAD THE GAME</h1>
        <p className="page-subtitle">THE SERVER DID NOT ANSWER. IS THE API RUNNING?</p>
        <button
          id="scenarios-retry-btn"
          className="btn-pink large"
          onClick={() => refetch()}
          disabled={isFetching}
        >
          ↻ RETRY
        </button>
      </main>
    );
  }

  return <ScenariosContext.Provider value={data}>{children}</ScenariosContext.Provider>;
}

/** Returns { preTest, quest, postTest, topics, topicTips, sessionId } from GET /api/scenarios. */
export function useScenarios() {
  const ctx = useContext(ScenariosContext);
  if (!ctx) throw new Error('useScenarios must be used inside <ScenariosProvider>');
  return ctx;
}
