export default function ErrorMessage({ error }) {
  if (!error) return null

  return (
    <div className="error-message" role="alert">
      <strong>Couldn't load weather</strong>
      <p>{error.message || 'Something went wrong. Please try again.'}</p>
    </div>
  )
}
