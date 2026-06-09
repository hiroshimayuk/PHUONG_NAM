import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Standalone output cho Docker production — giảm image size ~80%
  output: "standalone",

  // API rewrites: trong production Docker, nginx sẽ handle proxy
  // nhưng giữ config này để dev mode vẫn hoạt động
  async rewrites() {
    return [
      {
        source: "/api/v1/:path*",
        destination: `${process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:8080"}/api/v1/:path*`,
      },
    ];
  },
};

export default nextConfig;
