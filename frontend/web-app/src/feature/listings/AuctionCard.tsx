import {Card, CardContent} from "@/components/ui/card";
import Link from "next/link";
import CountdownTimer from "@/feature/listings/CountdownTimer";
import CardImage from "@/feature/listings/CardImage";

type Props = {
    auction:any;
}
export default function AuctionCard({auction} :Props) {
    return (
        <Link href={`/listings/${auction.Id}`}>
            <Card className='relative mx-auto w-full pt-0'>
             <CardImage imageUrl={auction.imageUrl} />
                <div className='absolute bottom-18 left-2'>
                    <CountdownTimer auctionEnd={auction.auctionEnd} />
                </div>
                <CardContent className='flex justify-between items-center'>
                    <h3 className='text-muted-foreground'>
                        {auction.make} {auction.model}
                    </h3>
                    <p className='font-semibold text-sm'>{auction.year}</p>
                </CardContent>
               
            </Card>
        </Link>
    );
}