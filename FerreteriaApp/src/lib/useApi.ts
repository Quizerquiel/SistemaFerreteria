import { useCallback, useEffect, useState } from 'react'
import { ApiError } from '../api/client'

interface State<T> {
  data: T | undefined
  loading: boolean
  error: string | null
}

// Encapsula el patron fetch+loading+error que se repite en cada pagina que lista datos del backend.
export function useApi<T>(fetcher: () => Promise<T>, deps: unknown[] = []) {
  const [state, setState] = useState<State<T>>({ data: undefined, loading: true, error: null })

  const reload = useCallback(() => {
    setState((s) => ({ ...s, loading: true, error: null }))
    fetcher()
      .then((data) => setState({ data, loading: false, error: null }))
      .catch((err) => setState({ data: undefined, loading: false, error: err instanceof ApiError ? err.message : 'Error de conexion con el servidor' }))
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps)

  useEffect(() => {
    reload()
  }, [reload])

  return { ...state, reload }
}
