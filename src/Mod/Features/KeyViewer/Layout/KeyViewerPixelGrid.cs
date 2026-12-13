using System.Collections.Generic;

namespace DonQuixoteOverlay.KeyViewerContents
{
    // Places the viewer on whole screen pixels. With a fractional key side or gap
    // after the canvas and viewer scale, each edge rounds to a different pixel: gaps
    // and widths alternate by one pixel and move as the gap changes, and rows that end
    // together in layout units end a pixel apart. The grid measures the key side and
    // gap in whole pixels first and lays the rows out from those.
    internal readonly struct KeyViewerPixelGrid
    {
        // Screen pixels per layout unit, or 0 to leave the layout in units.
        internal readonly float Scale;
        internal readonly float Side, Foot, Gap, Touching;

        private KeyViewerPixelGrid(float scale, float gap)
        {
            gap = KeyViewerGeometry.ClampGap(gap);
            Scale = scale > 0 && !float.IsInfinity(scale) ? scale : 0;
            if (Scale == 0)
            {
                Side = KeyViewerMetrics.HandSide;
                Foot = KeyViewerMetrics.FootSide;
                Gap = gap;
                Touching = KeyViewerMetrics.Gap;
                return;
            }

            Side = System.Math.Max(1, Pixels(KeyViewerMetrics.HandSide, Scale)) / Scale;
            Foot = System.Math.Max(1, Pixels(KeyViewerMetrics.FootSide, Scale)) / Scale;
            Gap = Pixels(gap, Scale) / Scale;
            Touching = Pixels(KeyViewerMetrics.Gap, Scale) / Scale;
        }

        internal static KeyViewerPixelGrid For(float pixelsPerUnit, float gap) => new(pixelsPerUnit, gap);

        internal List<KeyViewerSlot> Hands(KeyviewerStyle style, bool footer) => KeyViewerGeometry.HandsOnLattice(style, footer, Side, Foot, Gap);
        internal List<KeyViewerSlot> Feet(int count) => KeyViewerGeometry.FeetOnLattice(count, Side, Foot, Gap, Touching);

        internal float Snap(float units) => Scale == 0 ? units : Pixels(units, Scale) / Scale;

        // Keys are centred vertically; snap their bottom edge and height instead, so a
        // key of an odd pixel height is not left on a half pixel.
        internal void Vertical(float centre, float height, out float snappedCentre, out float snappedHeight)
        {
            if (Scale == 0)
            {
                snappedCentre = centre;
                snappedHeight = height;
                return;
            }

            float pixels = System.Math.Max(1, Pixels(height, Scale));
            snappedHeight = pixels / Scale;
            snappedCentre = (Pixels(centre - height / 2, Scale) + pixels / 2) / Scale;
        }

        // A rain bar is centred on its key, so it differs from the key's whole-pixel
        // width by an even number of pixels or its edges fall between pixels.
        internal float RainWidth(int rowColor)
        {
            float width = KeyViewerMetrics.RainWidth(rowColor);
            if (Scale == 0)
                return width;
            float side = Pixels(Side, Scale);
            float rain = side - 2 * Pixels((side - width * Scale) / 2, 1);
            if (rain < 1)
                rain = side % 2 == 0 ? 2 : 1;
            return rain / Scale;
        }

        // The small bias keeps an edge that is a whole number of pixels from another on
        // the same side of a half pixel despite float error in the layout sums.
        private static float Pixels(float units, float scale) => (float)System.Math.Floor(units * scale + .5f + 1e-3f);
    }
}
