// Derived from JipperResourcePack by Jongyeol. Copyright (c) 2024, Jongyeol.
// BSD-3-Clause: see Licenses/JipperResourcePack-BSD-3-Clause.txt and THIRD-PARTY-NOTICES.md.
using System.Collections.Generic;

namespace DonQuixoteOverlay.KeyViewerContents
{
    internal static class KeyViewerGeometry
    {
        internal static List<KeyViewerSlot> Hands(KeyviewerStyle style, bool footer) => HandsWithGap(style, footer, KeyViewerMetrics.Gap);
        internal static float ClampGap(float gap) => float.IsNaN(gap) || float.IsInfinity(gap) ? KeyViewerMetrics.Gap : System.Math.Max(0, System.Math.Min(30, gap));
        internal static List<KeyViewerSlot> HandsWithGap(KeyviewerStyle style, bool footer, float gap) =>
            HandsOnLattice(style, footer, KeyViewerMetrics.HandSide, KeyViewerMetrics.FootSide, ClampGap(gap));

        // Every edge is a whole number of key sides and gaps from the origin, plus the
        // source's fixed offsets. KeyViewerPixelGrid passes a side and gap that are whole
        // screen pixels, so keys that share an edge in these units share it on screen.
        internal static List<KeyViewerSlot> HandsOnLattice(KeyviewerStyle style, bool footer, float side, float slim, float gap)
        {
            float step = side + gap, span = 8 * side + 7 * gap;
            float lower = side / 2, upper = side + gap + side / 2;
            var result = new List<KeyViewerSlot>();
            if (style == KeyviewerStyle.Key4 || style == KeyviewerStyle.Key8)
            {
                int count = style == KeyviewerStyle.Key4 ? 4 : 8;
                float width = count * side + (count - 1) * gap;
                for (int i = 0; i < count; i++)
                    result.Add(new KeyViewerSlot(i, step * i, upper, side, 0, height: side));
                float half = (width - gap) / 2;
                result.Add(new KeyViewerSlot(-1, 0, lower, half, -1, height: side));
                result.Add(new KeyViewerSlot(-2, half + gap, lower, half, -1, height: side));
                return result;
            }

            // Key16 keeps the source's 2-unit gap above the slim footer, or 6 units
            // below the rows without it.
            float bottom = footer ? slim + 2 + gap + side / 2 : 6 + side / 2;
            float top = style == KeyviewerStyle.Key16 ? bottom + side + gap : upper;
            for (int i = 0; i < 8; i++)
                result.Add(new KeyViewerSlot(i, step * i, top, side, 0, height: side));
            if (style == KeyviewerStyle.Key16)
            {
                int[] order =
                {
                    12,
                    13,
                    9,
                    8,
                    10,
                    11,
                    14,
                    15
                };
                for (int i = 0; i < 8; i++)
                    result.Add(new KeyViewerSlot(order[i], step * i, bottom, side, 1, i, height: side));
            }

            if (style == KeyviewerStyle.Key12)
            {
                int[] order =
                {
                    9,
                    8,
                    10,
                    11
                };
                for (int i = 0; i < 4; i++)
                    result.Add(new KeyViewerSlot(order[i], (2 + i) * step, lower, side, 1, i + 2, height: side));
            }
            else if (style == KeyviewerStyle.Key10)
            {
                result.Add(new KeyViewerSlot(8, 3 * step, lower, side, 1, 3, height: side));
                result.Add(new KeyViewerSlot(9, 4 * step, lower, side, 1, 4, height: side));
            }

            if (style == KeyviewerStyle.Key16)
            {
                if (footer)
                {
                    float half = (span - gap) / 2;
                    result.Add(new KeyViewerSlot(-1, 0, slim / 2, half, -1, -1, true, slim));
                    result.Add(new KeyViewerSlot(-2, half + gap, slim / 2, half, -1, -1, true, slim));
                }
            }
            else
            {
                float width = style == KeyviewerStyle.Key10 ? 3 * side + 2 * gap : 2 * side + gap;
                result.Add(new KeyViewerSlot(-1, 0, lower, width, -1, height: side));
                result.Add(new KeyViewerSlot(-2, span - width, lower, width, -1, height: side));
            }

            return result;
        }

        internal static List<KeyViewerSlot> Feet(int count) => FeetWithGap(count, KeyViewerMetrics.Gap);
        internal static List<KeyViewerSlot> FeetWithGap(int count, float gap) =>
            FeetOnLattice(count, KeyViewerMetrics.HandSide, KeyViewerMetrics.FootSide, ClampGap(gap), KeyViewerMetrics.Gap);

        // touching is the gap at which the two foot rows meet; wider gaps separate them.
        internal static List<KeyViewerSlot> FeetOnLattice(int count, float side, float foot, float gap, float touching)
        {
            var result = new List<KeyViewerSlot>();
            int width = count > 10 ? count / 2 : count, rows = count > 10 ? 2 : 1;
            for (int row = 0; row < rows; row++)
            {
                int column = 0;
                for (int parity = 0; parity < 2; parity++)
                    for (int i = parity; i < width; i += 2)
                        // The old foot rows touch vertically. Preserve that at the default,
                        // increase their separation with the gap, and never overlap them.
                        result.Add(new KeyViewerSlot(20 + row * width + i, 8 * side + 8 * gap + (foot + gap) * column++, foot / 2 + (foot + System.Math.Max(0, gap - touching)) * row, foot, -1, -1, true, foot));
            }

            return result;
        }
    }
}
