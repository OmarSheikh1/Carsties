import React from 'react';
import AuctionCard from "@/feature/listings/AuctionCard";

async function getListings()
{
    const res = await fetch('http://100.78.183.113:6001/search');
    
    if (!res.ok) throw new Error('Failed to fetch data');
    
    return res.json();
}

async function Listings() {
    const data = await getListings();
    return (
            <div className='grid grid-cols-4 gap-6'>
                {data.results.map((auction : any) => (
                    <AuctionCard auction={auction} key={auction.id}>
                        
                    </AuctionCard>
                ))}
            </div>
    );
}

export default Listings;