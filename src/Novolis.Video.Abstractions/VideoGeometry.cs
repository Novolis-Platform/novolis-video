namespace Novolis.Video;

/// <summary>Calculates fit, zoom, pan, and source-display coordinates.</summary>
public static class VideoGeometry
{
    /// <summary>Calculates a centered fit for a video frame on a surface.</summary>
    public static VideoFit CalculateFit(
        double surfaceWidth,
        double surfaceHeight,
        int videoWidth,
        int videoHeight,
        double zoom,
        double panX,
        double panY)
    {
        if (surfaceWidth <= 0
            || surfaceHeight <= 0
            || videoWidth <= 0
            || videoHeight <= 0)
        {
            return default;
        }

        var scale = Math.Min(surfaceWidth / videoWidth, surfaceHeight / videoHeight);
        var clampedZoom = Math.Clamp(zoom, 1, 4);
        var baseWidth = videoWidth * scale;
        var baseHeight = videoHeight * scale;
        var (renderedWidth, renderedHeight, clampedPanX, clampedPanY) =
            ComputeRenderedAndPan(surfaceWidth, surfaceHeight, baseWidth, baseHeight, clampedZoom, panX, panY);
        var (originX, originY) = ComputeOrigin(
            surfaceWidth,
            surfaceHeight,
            baseWidth,
            baseHeight,
            clampedZoom,
            clampedPanX,
            clampedPanY);

        return new VideoFit(scale, clampedZoom, originX, originY, renderedWidth, renderedHeight, clampedPanX, clampedPanY);
    }

    private static (double RenderedWidth, double RenderedHeight, double PanX, double PanY) ComputeRenderedAndPan(
        double surfaceWidth,
        double surfaceHeight,
        double baseWidth,
        double baseHeight,
        double zoom,
        double panX,
        double panY)
    {
        var renderedWidth = baseWidth * zoom;
        var renderedHeight = baseHeight * zoom;
        var maxPanX = Math.Max(0, (renderedWidth - surfaceWidth) / 2);
        var maxPanY = Math.Max(0, (renderedHeight - surfaceHeight) / 2);
        return (renderedWidth, renderedHeight, Math.Clamp(panX, -maxPanX, maxPanX), Math.Clamp(panY, -maxPanY, maxPanY));
    }

    private static (double OriginX, double OriginY) ComputeOrigin(
        double surfaceWidth,
        double surfaceHeight,
        double baseWidth,
        double baseHeight,
        double zoom,
        double panX,
        double panY)
    {
        var centerX = surfaceWidth / 2;
        var centerY = surfaceHeight / 2;
        var originX = centerX + ((surfaceWidth - baseWidth) / 2 - centerX) * zoom + panX;
        var originY = centerY + ((surfaceHeight - baseHeight) / 2 - centerY) * zoom + panY;
        return (originX, originY);
    }

    /// <summary>
    /// Maps a point in the fitted surface to the selected source display.
    /// </summary>
    public static bool TryMapPoint(
        VideoFit fit,
        double pointX,
        double pointY,
        int videoWidth,
        int videoHeight,
        int displayLeft,
        int displayTop,
        int displayWidth,
        int displayHeight,
        out double sourceX,
        out double sourceY)
    {
        sourceX = 0;
        sourceY = 0;
        if (fit.Scale <= 0
            || videoWidth <= 0
            || videoHeight <= 0
            || pointX < fit.OriginX
            || pointY < fit.OriginY
            || pointX >= fit.OriginX + fit.RenderedWidth
            || pointY >= fit.OriginY + fit.RenderedHeight)
        {
            return false;
        }

        var transformedScale = fit.Scale * fit.Zoom;
        sourceX = displayLeft + Math.Clamp(
            (pointX - fit.OriginX) / transformedScale,
            0,
            videoWidth - 1)
            * (displayWidth > 0
                ? (double)displayWidth / videoWidth
                : 1);
        sourceY = displayTop + Math.Clamp(
            (pointY - fit.OriginY) / transformedScale,
            0,
            videoHeight - 1)
            * (displayHeight > 0
                ? (double)displayHeight / videoHeight
                : 1);
        return true;
    }
}
