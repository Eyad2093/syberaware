import { useState, type FormEvent } from 'react'
import { api } from '../lib/api'

export default function LoginPage() {
  const [email, setEmail] = useState('')
  const [message, setMessage] = useState('')

  async function submit(event: FormEvent) {
    event.preventDefault()
    try {
      await api.post('/auth/send-magic-link', { email })
      setMessage('Login link created. While developing, open it from the API terminal window.')
    } catch {
      setMessage('Could not reach the API, or the email is not valid.')
    }
  }

  return (
    <form onSubmit={submit} className="mx-auto mt-24 flex max-w-sm flex-col gap-3 p-4">
      <h1 className="text-2xl font-semibold">Log in</h1>
      <label htmlFor="email">Email</label>
      <input id="email" type="email" required value={email}
        onChange={(e) => setEmail(e.target.value)} className="rounded border p-2" />
      <button className="rounded bg-blue-600 p-2 text-white">Send login link</button>
      <p role="status">{message}</p>
    </form>
  )
}
