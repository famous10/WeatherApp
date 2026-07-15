export default function CurrentWeather({ data }) {
  if (!data) return null

  const { location, tempC, feelsLikeC, conditionText, conditionIcon, windKph, humidity, uvIndex } = data

  return (
    <div className="current-weather">
      <div className="location">
        <h2>{location.name}, {location.country}</h2>
        <p className="local-time">Local time: {location.localTime}</p>
      </div>

      <div className="main-reading">
        <img src={conditionIcon} alt={conditionText} />
        <div className="temp">{Math.round(tempC)}°C</div>
        <div className="condition">{conditionText}</div>
      </div>

      <div className="details">
        <div><span>Feels like</span> {Math.round(feelsLikeC)}°C</div>
        <div><span>Wind</span> {windKph} kph</div>
        <div><span>Humidity</span> {humidity}%</div>
        <div><span>UV Index</span> {uvIndex}</div>
      </div>
    </div>
  )
}
