import { useState, useEffect, useCallback } from 'react'
import SearchBar from './components/SearchBar'
import CurrentWeather from './components/CurrentWeather'
import Forecast from './components/Forecast'
import ErrorMessage from './components/ErrorMessage'
import { getCurrentWeather, getForecast } from './services/weatherApi'
import './App.css'

export default function App() {
  const [city, setCity] = useState('Lagos')
  const [current, setCurrent] = useState(null)
  const [forecast, setForecast] = useState(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)

  const loadWeather = useCallback(async (query) => {
    setLoading(true)
    setError(null)
    try {
      // fetch both concurrently since they're independent requests
      const [currentData, forecastData] = await Promise.all([
        getCurrentWeather(query),
        getForecast(query, 3)
      ])
      setCurrent(currentData)
      setForecast(forecastData)
    } catch (err) {
      setError(err)
      setCurrent(null)
      setForecast(null)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadWeather(city)
  }, []) // load default city on mount

  function handleSelectLocation(query) {
    setCity(query)
    loadWeather(query)
  }

  return (
    <div className="app">
      <header>
        <h1>Weather</h1>
        <p className="subtitle">Powered by WeatherAPI.com</p>
      </header>

      <SearchBar onSelectLocation={handleSelectLocation} />

      {loading && <div className="loading">Loading...</div>}

      <ErrorMessage error={error} />

      {!loading && !error && (
        <>
          <CurrentWeather data={current} />
          <Forecast data={forecast} />
        </>
      )}
    </div>
  )
}
