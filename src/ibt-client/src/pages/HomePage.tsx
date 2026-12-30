import { useQuery } from '@tanstack/react-query'
import { api, type Result } from '../lib/api'

interface Me { fullName: string; email: string; roles: string }

// The API may send the user directly or inside { success, data }, so accept both.
async function getMe(): Promise<Me> {
  const { data } = await api.get<Me | Result<Me>>('/auth/me')
  if ('success' in data) {
    if (!data.data) throw new Error(data.message ?? 'Not logged in')
    return data.data
  }
  return data
}

export default function HomePage() {
  const { data, isPending, error } = useQuery({ queryKey: ['me'], queryFn: getMe })

  if (isPending) return <p className="p-8">Loading...</p>
  if (error) return <p className="p-8">Could not load your account.</p>
  return <p className="p-8">Hello {data.fullName} ({data.roles})</p>
}
