import { useEffect, useState } from 'react'
import { getGreeting, type Greeting } from '../api/greeting.ts'

export default function HomePage() {
  const [greeting, setGreeting] = useState<Greeting | null>(null)

  useEffect(() => {
    getGreeting().then(setGreeting)
  }, [])

  return (
    <main>
      <h1>サロン・メタン</h1>
      <p>{greeting?.message}</p>
    </main>
  )
}
