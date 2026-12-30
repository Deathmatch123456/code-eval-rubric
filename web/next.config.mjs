export default {
  async rewrites() {
    const api = process.env.API_URL || "http://localhost:5055";
    return ["compare", "signup", "login", "logout", "me"].map((p) => ({ source: `/api/${p}`, destination: `${api}/${p}` }));
  },
};
