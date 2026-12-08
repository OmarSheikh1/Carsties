import Listings from "@/feature/listings/Listings";
import {Suspense} from "react";

export default function Home() {
  return (
      <div>
          <Suspense fallback={<div>Loading listings...</div>}>
            <Listings></Listings>
          </Suspense>
      </div>
  );
}
