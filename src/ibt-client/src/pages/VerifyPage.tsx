import { useEffect, useRef, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { api, saveTokens, type Result, type Tokens } from '../lib/api'

export default function VerifyPage() {
  const [params] = useSearchParams()
  const navigate = useNavigate()
  const [error, setError] = useState('')
  // The link works once, and React runs effects twice in development. Send it only once.
  const sent = useRef(false)

  useEffect(() => {
    if (sent.current) return
    sent.current = true
    api.post<Result<Tokens>>('/auth/verify', { token: params.get('token') })
      .then(({ data }) => {
        if (!data.success || !data.data) return setError(data.message ?? 'Login failed.')
        saveTokens(data.data)
        navigate('/', { replace: true })
      })
      .catch(() => setError('Login failed. Ask for a new link.'))
  }, [params, navigate])

  return <p className="p-8">{error || 'Logging you in...'}</p>
}
