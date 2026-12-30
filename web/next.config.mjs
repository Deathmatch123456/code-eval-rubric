export default {
  async rewrites() {
    return [{ source: "/api/compare", destination: "http://localhost:5055/compare" }];
  },
};
