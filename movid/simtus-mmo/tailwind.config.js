/** @type {import('tailwindcss').Config} */
module.exports = {
  important: true, // <--- ESTO hará que todas tus clases funcionen sobre PrimeNG
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {},
  },
  plugins: [],
}