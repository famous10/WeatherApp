import { useState, useEffect, useRef } from 'react'
import { searchLocations } from '../services/weatherApi'

export default function SearchBar({ onSelectLocation }) {
  const [query, setQuery] = useState('')
  const [suggestions, setSuggestions] = useState([])
  const [showSuggestions, setShowSuggestions] = useState(false)
  const debounceRef = useRef(null)

  useEffect(() => {
    if (debounceRef.current) clearTimeout(debounceRef.current)

    if (query.trim().length < 2) {
      setSuggestions([])
      return
    }

    debounceRef.current = setTimeout(async () => {
      try {
        const results = await searchLocations(query)
        setSuggestions(results)
        setShowSuggestions(true)
      } catch {
        setSuggestions([])
      }
    }, 350) // debounce so we don't hit the API on every keystroke

    return () => clearTimeout(debounceRef.current)
  }, [query])

  function handleSelect(place) {
    const label = `${place.name}, ${place.country}`
    setQuery(label)
    setShowSuggestions(false)
    onSelectLocation(label)
  }

  function handleSubmit(e) {
    e.preventDefault()
    if (query.trim()) {
      setShowSuggestions(false)
      onSelectLocation(query.trim())
    }
  }

  return (
    <div className="search-bar">
      <form onSubmit={handleSubmit}>
        <input
          type="text"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          onFocus={() => suggestions.length > 0 && setShowSuggestions(true)}
          placeholder="Search for a city..."
          aria-label="Search for a city"
        />
        <button type="submit">Search</button>
      </form>

      {showSuggestions && suggestions.length > 0 && (
        <ul className="suggestions">
          {suggestions.map((s) => (
            <li key={s.id} onClick={() => handleSelect(s)}>
              {s.name}, {s.region ? `${s.region}, ` : ''}{s.country}
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
