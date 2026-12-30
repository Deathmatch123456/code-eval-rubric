export default {
  async rewrites() {
    return [{ source: "/api/compare", destination: (process.env.API_URL || "http://localhost:5055") + "/compare" }];
  },
};
