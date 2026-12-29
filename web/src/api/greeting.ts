export type Greeting = { message: string }

export const getGreeting = (): Promise<Greeting> =>
  fetch('/api/greeting').then((r) => r.json())
