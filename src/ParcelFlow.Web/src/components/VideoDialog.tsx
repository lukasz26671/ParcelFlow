import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import type { VideoItem } from '@/features/videos/video-item'
import { youtubeEmbedUrl } from '@/features/videos/youtube'

type VideoDialogProps = {
  video: VideoItem | null
  onClose: () => void
}

export function VideoDialog({ video, onClose }: VideoDialogProps) {
  return (
    <Dialog open={!!video} onOpenChange={(open) => !open && onClose()}>
      <DialogContent className="w-[calc(100%-2rem)] gap-3 sm:max-w-4xl">
        <DialogHeader>
          <DialogTitle>{video?.title}</DialogTitle>
          <DialogDescription>{video?.description}</DialogDescription>
        </DialogHeader>
        {video ? (
          <div className="bg-muted aspect-video w-full overflow-hidden rounded-lg">
            <iframe
              key={video.youtubeId}
              title={video.title}
              src={youtubeEmbedUrl(video.youtubeId)}
              className="size-full"
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; fullscreen"
              allowFullScreen
              referrerPolicy="strict-origin-when-cross-origin"
            />
          </div>
        ) : null}
      </DialogContent>
    </Dialog>
  )
}