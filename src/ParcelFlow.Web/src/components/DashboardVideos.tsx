import { useState } from 'react'
import { VideoDialog } from '@/components/VideoDialog'
import { VideoTile } from '@/components/VideoTile'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import type { VideoItem } from '@/features/videos/video-item'
import { videos } from '@/features/videos/videos'

export function DashboardVideos() {
  const [active, setActive] = useState<VideoItem | null>(null)

  return (
    <Card className="h-full xl:col-span-6">
      <CardHeader className="border-b">
        <CardTitle>Filmy</CardTitle>
      </CardHeader>
      <CardContent>
        <div className="grid gap-4 sm:grid-cols-2">
          {videos.map((video) => (
            <VideoTile key={video.youtubeId} video={video} onOpen={setActive} />
          ))}
        </div>
      </CardContent>
      <VideoDialog video={active} onClose={() => setActive(null)} />
    </Card>
  )
}
