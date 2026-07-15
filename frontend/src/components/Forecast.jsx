export default function Forecast({ data }) {
  if (!data || !data.days || data.days.length === 0) return null

  return (
    <div className="forecast">
      <h3>3-Day Forecast</h3>
      <div className="forecast-days">
        {data.days.map((day) => (
          <div className="forecast-day" key={day.date}>
            <div className="date">
              {new Date(day.date).toLocaleDateString(undefined, { weekday: 'short', month: 'short', day: 'numeric' })}
            </div>
            <img src={day.conditionIcon} alt={day.conditionText} />
            <div className="condition">{day.conditionText}</div>
            <div className="temps">
              <span className="max">{Math.round(day.maxTempC)}°</span>
              <span className="min">{Math.round(day.minTempC)}°</span>
            </div>
            <div className="rain">🌧 {day.chanceOfRain}%</div>
          </div>
        ))}
      </div>
    </div>
  )
}
