using UnityEngine;

namespace DonQuixoteOverlay
{
    internal static class OverlayPlacement
    {
        internal const float TimingHeight = 23.4f;
        private const float MeterGap = 6f;
        internal static readonly Vector2 FallbackMeterAnchor = new Vector2(0f, 126f);

        internal static Vector2 MeterAnchor(Vector2 meterTopCenter, Rect meterCanvas, Rect overlayCanvas)
        {
            if (!(meterCanvas.width > 0f && meterCanvas.height > 0f && overlayCanvas.width > 0f && overlayCanvas.height > 0f))
                return FallbackMeterAnchor;
            float x = (meterTopCenter.x - meterCanvas.xMin) / meterCanvas.width;
            float y = (meterTopCenter.y - meterCanvas.yMin) / meterCanvas.height;
            if (!(x >= 0f && x <= 1f && y >= 0f && y <= 1f))
                return FallbackMeterAnchor;
            return new Vector2((x - .5f) * overlayCanvas.width, y * overlayCanvas.height + MeterGap);
        }

        internal static Vector2 Detailed(Vector2 meterAnchor, LayoutData layout) => meterAnchor + new Vector2(layout.DetailedPerfectX, layout.DetailedPerfectY);
        internal static Vector2 Timing(Vector2 meterAnchor, LayoutData layout) => meterAnchor + new Vector2(layout.TimingRangesX, TimingHeight + layout.TimingRangesY);
    }
}
