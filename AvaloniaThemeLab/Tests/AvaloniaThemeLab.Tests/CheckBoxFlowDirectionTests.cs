using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>A right-to-left CheckBox flips its box-and-label layout without mirroring the checkmark tick.</summary>
public sealed class CheckBoxFlowDirectionTests
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Right_to_left_checkbox_places_box_on_the_right_without_mirroring_the_tick(bool isDark)
    {
        var ltr = new CheckBox
        {
            Content = "Auto-save:",
            FlowDirection = FlowDirection.LeftToRight,
            IsChecked = true,
        };
        var rtl = new CheckBox
        {
            Content = "Auto-save:",
            FlowDirection = FlowDirection.RightToLeft,
            IsChecked = true,
        };

        var panel = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 12,
            Children = { ltr, rtl },
        };

        AssertRtlLayoutAndNaturalTick(panel, ltr, rtl, "direct RTL", isDark);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Inherited_right_to_left_checkbox_places_box_on_the_right_without_mirroring_the_tick(bool isDark)
    {
        var ltr = new CheckBox
        {
            Content = "Auto-save:",
            FlowDirection = FlowDirection.LeftToRight,
            IsChecked = true,
        };
        var inheritedRtl = new CheckBox
        {
            Content = "Auto-save:",
            IsChecked = true,
        };
        Assert.False(inheritedRtl.IsSet(Visual.FlowDirectionProperty),
            "Test setup error: inherited-RTL CheckBox must not set FlowDirection locally.");
        var rtlContainer = new Border
        {
            FlowDirection = FlowDirection.RightToLeft,
            Child = inheritedRtl,
        };

        var panel = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 12,
            Children = { ltr, rtlContainer },
        };

        AssertRtlLayoutAndNaturalTick(panel, ltr, inheritedRtl, "inherited RTL", isDark, requireInheritedFlowDirection: true);
    }

    private static void AssertRtlLayoutAndNaturalTick(
        Control content,
        CheckBox ltr,
        CheckBox rtl,
        string rtlKind,
        bool isDark,
        bool requireInheritedFlowDirection = false)
    {
        var window = new Window { Width = 320, Height = 160, Content = content };
        TestTheme.With(theme => theme.IsDark = isDark);

        try
        {
            window.Show();
            for (var i = 0; i < 3; i++)
            {
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }

            if (requireInheritedFlowDirection)
            {
                Assert.Equal(FlowDirection.RightToLeft, rtl.FlowDirection);
            }

            // Layout follows FlowDirection: box left of label in LTR, right of label in RTL.
            var ltrBox = FindBox(ltr);
            var ltrLabel = FindLabel(ltr);
            var rtlBox = FindBox(rtl);
            var rtlLabel = FindLabel(rtl);

            Assert.True(CenterXInWindow(ltrBox, window) < CenterXInWindow(ltrLabel, window),
                "LTR CheckBox should place its box to the left of the label.");
            Assert.True(CenterXInWindow(rtlBox, window) > CenterXInWindow(rtlLabel, window),
                $"{rtlKind} CheckBox should place its box to the right of the label.");

            // Not disposed: the headless platform owns the frame it hands back.
            var frame = window.CaptureRenderedFrame()!;
            var ltrRect = WindowPixelRect(ltrBox, window);
            var rtlRect = WindowPixelRect(rtlBox, window);

            Assert.Equal(ltrRect.Width, rtlRect.Width);
            Assert.Equal(ltrRect.Height, rtlRect.Height);

            var ltrPixels = ReadPixels(frame, ltrRect);
            var rtlPixels = ReadPixels(frame, rtlRect);

            // Absolute orientation from rendered tick pixels catches global mirroring where both boxes flip together.
            AssertNaturalTickOrientation(frame, ltr, window, "LTR", isDark);
            AssertNaturalTickOrientation(frame, rtl, window, rtlKind, isDark);

            // Sanity check: the checkmark inside the box is visibly asymmetric so mirroring is detectable.
            var ltrSelfMirrorDiff = MeanChannelDiff(ltrPixels, ltrPixels, ltrRect.Width, ltrRect.Height, mirrorSecond: true);
            Assert.True(ltrSelfMirrorDiff > 1.0,
                $"Expected an asymmetric tick glyph in the LTR box, but self-mirror diff was {ltrSelfMirrorDiff:0.00}.");

            var sameOrientationDiff = MeanChannelDiff(ltrPixels, rtlPixels, ltrRect.Width, ltrRect.Height, mirrorSecond: false);
            var mirroredOrientationDiff = MeanChannelDiff(ltrPixels, rtlPixels, ltrRect.Width, ltrRect.Height, mirrorSecond: true);

            Assert.True(sameOrientationDiff < mirroredOrientationDiff && sameOrientationDiff < 1.0,
                $"{rtlKind} CheckBox tick is mirrored (isDark={isDark}): same-orientation diff={sameOrientationDiff:0.00}, mirrored diff={mirroredOrientationDiff:0.00}.");
        }
        finally
        {
            window.Close();
        }
    }

    private static void AssertNaturalTickOrientation(
        WriteableBitmap frame,
        CheckBox checkBox,
        Window window,
        string label,
        bool isDark)
    {
        var tickRect = WindowPixelRect(FindTickViewbox(checkBox), window);
        Assert.True(tickRect.Width >= 2 && tickRect.Height >= 2,
            $"Expected a non-empty rendered TickViewbox for {label} (isDark={isDark}), got {tickRect.Width}x{tickRect.Height}.");

        var pixels = ReadPixels(frame, tickRect);
        var background = MostFrequentColor(pixels);

        var leftMax = tickRect.Width / 2;
        var rightMin = tickRect.Width - leftMax;
        var topMax = tickRect.Height / 2;
        var bottomMin = tickRect.Height - topMax;

        var topLeft = 0;
        var topRight = 0;
        var bottomLeft = 0;
        var bottomRight = 0;

        for (var y = 0; y < tickRect.Height; y++)
        {
            for (var x = 0; x < tickRect.Width; x++)
            {
                if (MaxChannelDiff(pixels[y * tickRect.Width + x], background) < 32)
                    continue;

                if (y < topMax)
                {
                    if (x < leftMax) topLeft++;
                    else if (x >= rightMin) topRight++;
                }
                else if (y >= bottomMin)
                {
                    if (x < leftMax) bottomLeft++;
                    else if (x >= rightMin) bottomRight++;
                }
            }
        }

        var totalInk = topLeft + topRight + bottomLeft + bottomRight;
        Assert.True(totalInk > 0,
            $"Expected visible checkmark ink in TickViewbox for {label} (isDark={isDark}), got TL={topLeft}, TR={topRight}, BL={bottomLeft}, BR={bottomRight}.");
        Assert.True(topRight > topLeft && bottomLeft > bottomRight,
            $"Checkmark tick is not in natural left-to-right orientation for {label} (isDark={isDark}): TL={topLeft}, TR={topRight}, BL={bottomLeft}, BR={bottomRight}.");
    }

    private static Border FindBox(CheckBox checkBox) =>
        checkBox.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "NormalRectangle");

    private static Viewbox FindTickViewbox(CheckBox checkBox) =>
        checkBox.GetVisualDescendants().OfType<Viewbox>().Single(v => v.Name == "TickViewbox");

    private static ContentPresenter FindLabel(CheckBox checkBox) =>
        checkBox.GetVisualDescendants().OfType<ContentPresenter>().Single(p => p.Name == "PART_ContentPresenter");

    private static double CenterXInWindow(Visual visual, Window window) =>
        visual.TranslatePoint(new Point(visual.Bounds.Width / 2, visual.Bounds.Height / 2), window)!.Value.X;

    private static PixelRect WindowPixelRect(Visual visual, Window window)
    {
        var p0 = visual.TranslatePoint(new Point(0, 0), window)!.Value;
        var p1 = visual.TranslatePoint(new Point(visual.Bounds.Width, visual.Bounds.Height), window)!.Value;
        var left = (int)Math.Round(Math.Min(p0.X, p1.X));
        var top = (int)Math.Round(Math.Min(p0.Y, p1.Y));
        var right = (int)Math.Round(Math.Max(p0.X, p1.X));
        var bottom = (int)Math.Round(Math.Max(p0.Y, p1.Y));
        return new PixelRect(left, top, right - left, bottom - top);
    }

    private static uint[] ReadPixels(WriteableBitmap frame, PixelRect rect)
    {
        var pixels = new uint[rect.Width * rect.Height];
        var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            frame.CopyPixels(rect, handle.AddrOfPinnedObject(), pixels.Length * sizeof(uint), rect.Width * sizeof(uint));
        }
        finally
        {
            handle.Free();
        }

        return pixels;
    }

    private static uint MostFrequentColor(uint[] pixels)
    {
        var counts = new Dictionary<uint, int>();
        var bestColor = pixels[0];
        var bestCount = 0;

        foreach (var pixel in pixels)
        {
            var count = counts.TryGetValue(pixel, out var existing) ? existing + 1 : 1;
            counts[pixel] = count;
            if (count > bestCount)
            {
                bestCount = count;
                bestColor = pixel;
            }
        }

        return bestColor;
    }

    private static int MaxChannelDiff(uint first, uint second)
    {
        var r = Math.Abs((int)((first >> 16) & 0xFF) - (int)((second >> 16) & 0xFF));
        var g = Math.Abs((int)((first >> 8) & 0xFF) - (int)((second >> 8) & 0xFF));
        var b = Math.Abs((int)(first & 0xFF) - (int)(second & 0xFF));
        return Math.Max(r, Math.Max(g, b));
    }

    private static double MeanChannelDiff(uint[] first, uint[] second, int width, int height, bool mirrorSecond)
    {
        double total = 0;
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var a = first[y * width + x];
                var bx = mirrorSecond ? width - 1 - x : x;
                var b = second[y * width + bx];

                total += Math.Abs((int)((a >> 16) & 0xFF) - (int)((b >> 16) & 0xFF));
                total += Math.Abs((int)((a >> 8) & 0xFF) - (int)((b >> 8) & 0xFF));
                total += Math.Abs((int)(a & 0xFF) - (int)(b & 0xFF));
            }
        }

        return total / (width * height * 3.0);
    }
}
