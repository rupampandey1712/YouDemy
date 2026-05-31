import type { Config } from "tailwindcss";

const config: Config = {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}", "./lib/**/*.{ts,tsx}"],
  theme: {
    extend: {
      colors: {
        ink: "#17201b",
        moss: "#2f5d50",
        fern: "#6a9b7d",
        oat: "#f4efe6",
        linen: "#fbfaf7",
        rust: "#bd5b3b",
        blue: "#2b63c6"
      },
      boxShadow: {
        panel: "0 18px 50px rgba(23, 32, 27, 0.08)"
      }
    }
  },
  plugins: []
};

export default config;
