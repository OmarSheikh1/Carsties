import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  /* config options here */
  cacheComponents: true,
  partialPrefetching: true,
  reactCompiler: true,
  logging : {
    fetches : {
      fullUrl: true
    }
  },
  images:{
    remotePatterns:[
      {protocol:'https',hostname:'cdn.pixabay.com'},
      {protocol:'https',hostname:'loremflickr.com'}
    ]
  },
  turbopack: {
    rules: {
      "*.css": {
        loaders: ["@tailwindcss/turbopack"],
        as: "*.css",
      },
    },
  },
};

export default nextConfig;
