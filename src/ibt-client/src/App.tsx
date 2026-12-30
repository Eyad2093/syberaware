import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import SyberAwareApp from './syberaware/SyberAwareApp'

const queryClient = new QueryClient()

// SyberAware has no login, so "/" opens the game directly (no RequireLogin).
// The template's LoginPage, VerifyPage and HomePage stay in src/pages, unused.
export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<SyberAwareApp />} />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  )
}
