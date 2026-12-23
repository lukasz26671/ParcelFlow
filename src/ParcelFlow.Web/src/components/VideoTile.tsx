import { useState } from 'react'
import { Play } from 'lucide-react'
import type { VideoItem } from '@/features/videos/video-item'
import { youtubeThumbnailUrl } from '@/features/videos/youtube'

type VideoTileProps = {
  video: VideoItem
  onOpen: (video: VideoItem) => void
}

export function VideoTile({ video, onOpen }: VideoTileProps) {
  const [thumbFailed, setThumbFailed] = useState(false)

  return (
    <button
      type="button"
      onClick={() => onOpen(video)}
      className="group bg-card border-border focus-visible:ring-ring grid overflow-hidden rounded-xl border text-left shadow-sm transition-shadow outline-none hover:shadow-md focus-visible:ring-2"
      aria-label={`Odtwórz film: ${video.title}`}
    >
      <div className="bg-muted relative aspect-video overflow-hidden">
        {thumbFailed ? (
          <div className="from-primary/20 to-muted absolute inset-0 bg-gradient-to-br" />
        ) : (
          <img
            src={youtubeThumbnailUrl(video.youtubeId)}
            alt=""
            loading="lazy"
            className="size-full object-cover transition-transform duration-300 group-hover:scale-105"
            onError={() => setThumbFailed(true)}
          />
        )}
        <span className="absolute inset-0 grid place-items-center bg-black/20 transition-colors group-hover:bg-black/35">
          <span className="bg-primary text-primary-foreground grid size-14 place-items-center rounded-full shadow-lg transition-transform group-hover:scale-110">
            <Play className="ml-0.5 size-6 fill-current" />
          </span>
        </span>
      </div>
      <div className="grid gap-1.5 p-4">
        <p className="font-medium">{video.title}</p>
        <p className="text-muted-foreground line-clamp-2 text-xs">{video.description}</p>
      </div>
    </button>
  )
}
