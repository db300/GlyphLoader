using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using WaterTrans.GlyphLoader;
using WaterTrans.GlyphLoader.Geometry;

namespace GlyphLoader.RenderLibrary
{
    /// <summary>
    /// 渲染帮助类(汉仪)
    /// </summary>
    public static class RenderHelper4Hanyi
    {
        /// <summary>
        /// 汉仪官网字体详情页头图
        /// </summary>
        /// <param name="fileName">字体文件名</param>
        /// <returns>头图svg字符串</returns>
        public static string HanyiWebsiteFontDetailBanner(string fileName)
        {
            Typeface tf;
            using (var fs = File.OpenRead(fileName))
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                tf = new Typeface(fs);
            }

            var row = arr.GetLength(0);//const int row = 4;
            var col = arr.GetLength(1);//const int col = 12;
            var width = col * em + (col - 1) * spaceX;

            var placements = new List<(PathGeometry Geometry, double X, double Y)>();
            var inkMinY = double.MaxValue;
            var inkMaxY = double.MinValue;

            //渲染中文
            for (var i = 0; i < row; i++)
            {
                for (var j = 0; j < col; j++)
                {
                    try
                    {
                        var glyphIndex = tf.CharacterToGlyphMap[arr[i, j][0]];
                        var geometry = tf.GetGlyphOutline(glyphIndex, em);
                        var baseline = tf.Baseline * em;
                        var glyphX = j * (em + spaceX);
                        var glyphY = i * (em + spaceY) + baseline;
                        SvgInkBounds.AccumulateY(geometry, glyphY, ref inkMinY, ref inkMaxY);
                        placements.Add((geometry, glyphX, glyphY));
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error rendering character '{arr[i, j]}': {ex.Message}");
                    }
                }
            }

            //渲染英文数字
            var x = 0D;
            var y = row * (em + spaceY);
            foreach (var c in s1)
            {
                try
                {
                    var glyphIndex = tf.CharacterToGlyphMap[c];
                    var geometry = tf.GetGlyphOutline(glyphIndex, em);
                    var advanceWidth = tf.AdvanceWidths[glyphIndex] * em;
                    var baseline = tf.Baseline * em;
                    SvgInkBounds.AccumulateY(geometry, y + baseline, ref inkMinY, ref inkMaxY);
                    placements.Add((geometry, x, y + baseline));
                    x += advanceWidth;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error rendering character '{c}': {ex.Message}");
                }
            }

            //渲染标点符号
            var length = s2.Length;
            x = width - length * em - (length - 1) * spaceX;
            for (var i = 0; i < length; i++)
            {
                try
                {
                    var glyphIndex = tf.CharacterToGlyphMap[s2[i]];
                    var geometry = tf.GetGlyphOutline(glyphIndex, em);
                    var baseline = tf.Baseline * em;
                    SvgInkBounds.AccumulateY(geometry, y + baseline, ref inkMinY, ref inkMaxY);
                    placements.Add((geometry, x + i * (em + spaceX), y + baseline));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error rendering character '{s2[i]}': {ex.Message}");
                }
            }

            //墨迹越过画布顶端时整体下移，保证顶部不被裁掉
            var shift = inkMinY < 0 ? Math.Ceiling(-inkMinY) : 0;
            var height = inkMaxY == double.MinValue
                ? (row + 1) * em + row * spaceY
                : Math.Ceiling(inkMaxY + inkMinY + (2 * shift));

            var body = new StringBuilder();
            foreach (var placement in placements)
            {
                var mini = placement.Geometry.Figures.ToString(placement.X, placement.Y + shift);
                body.AppendLine($"<path d='{mini}' fill='{color}' stroke='{color}' stroke-width='0' />");
            }

            var sb = new StringBuilder();
            sb.AppendLine($"<svg width='{width}' height='{height}' viewBox='0 0 {width} {height}' xmlns='http://www.w3.org/2000/svg' version='1.1'>");
            sb.Append(body);
            sb.AppendLine("</svg>");
#if DEBUG
            System.Diagnostics.Debug.WriteLine(sb);
#endif
            return sb.ToString();
        }

        private static readonly string[,] arr = new[,]
        {
            {"玉", "金", "露", "云", "律", "闰", "秋", "寒", "辰", "日", "宇", "天"},
            {"出", "生", "结", "腾", "吕", "余", "收", "来", "宿", "月", "宙", "地"},
            {"昆", "丽", "为", "致", "调", "成", "冬", "暑", "列", "盈", "洪", "玄"},
            {"冈", "水", "霜", "雨", "阳", "岁", "藏", "往", "张", "昃", "荒", "黄"}
        };
        private const string s1 = "ABCabc123";
        private const string s2 = "，。：；！？";
        private const int spaceX = 5;
        private const int spaceY = 1;
        private const double em = 30;
        private const string color = "white";//正式用
        //private const string color = "black";//测试用
    }

    public static class RenderHelper4HanyiLatin
    {
        public static string HanyiWebsiteFontDetailBanner(string fileName)
        {
            Typeface tf;
            using (var fs = File.OpenRead(fileName))
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                tf = new Typeface(fs);
            }

            //计算整图文件的宽
            var width = 0D;
            for (var i = 0; i < ss.Length; i++)
            {
                width = Math.Max(width, ss[i].Length * ems[i]);
            }

            var placements = new List<(PathGeometry Geometry, double X, double Y)>();
            var inkMinY = double.MaxValue;
            var inkMaxY = double.MinValue;

            var y = 15D;
            for (var i = 0; i < ss.Length; i++)
            {
                var em = ems[i];
                var s = ss[i];
                //计算当前文本行宽度
                var width0 = 0D;
                foreach (var c in s)
                {
                    var glyphIndex = tf.CharacterToGlyphMap[c];
                    var advanceWidth = tf.AdvanceWidths[glyphIndex] * em;
                    width0 += advanceWidth;
                }
                var x = (width - width0) / 2;
                foreach (var c in s)
                {
                    var glyphIndex = tf.CharacterToGlyphMap[c];
                    var geometry = tf.GetGlyphOutline(glyphIndex, em);
                    var advanceWidth = tf.AdvanceWidths[glyphIndex] * em;
                    var baseline = tf.Baseline * em;
                    SvgInkBounds.AccumulateY(geometry, y + baseline, ref inkMinY, ref inkMaxY);
                    placements.Add((geometry, x, y + baseline));
                    x += advanceWidth;
                }
                y += em + spaceY;
            }

            //墨迹越过画布顶端时整体下移，保证顶部不被裁掉
            var shift = inkMinY < 0 ? Math.Ceiling(-inkMinY) : 0;
            var height = inkMaxY == double.MinValue
                ? y
                : Math.Ceiling(inkMaxY + inkMinY + (2 * shift));

            var body = new StringBuilder();
            foreach (var placement in placements)
            {
                var mini = placement.Geometry.Figures.ToString(placement.X, placement.Y + shift);
                body.AppendLine($"<path d='{mini}' fill='{color}' stroke='{color}' stroke-width='0' />");
            }

            var sb = new StringBuilder();
            sb.AppendLine($"<svg width='{width}' height='{height}' viewBox='0 0 {width} {height}' xmlns='http://www.w3.org/2000/svg' version='1.1'>");
            sb.Append(body);
            sb.AppendLine("</svg>");
#if DEBUG
            System.Diagnostics.Debug.WriteLine(sb);
#endif
            return sb.ToString();
        }

        private static readonly string[] ss = new[]
        {
            "ABCDEFG",
            "abcdefghijklmnopqrstuvwxyz",
            "0123456789"
        };
        private static readonly int[] ems = new[] { 50, 20, 30 };
        private const int spaceY = 15;
        private const string color = "white";//black
    }

    /// <summary>
    /// 计算字形墨迹的垂直外接框(含曲线极值点)
    /// </summary>
    internal static class SvgInkBounds
    {
        /// <summary>
        /// 累加一个平移后字形的墨迹 y 范围
        /// </summary>
        /// <param name="geometry">字形轮廓</param>
        /// <param name="offsetY">y 方向平移量</param>
        /// <param name="minY">当前最小 y</param>
        /// <param name="maxY">当前最大 y</param>
        public static void AccumulateY(PathGeometry geometry, double offsetY, ref double minY, ref double maxY)
        {
            foreach (var figure in geometry.Figures)
            {
                Include(figure.StartPoint.Y + offsetY, ref minY, ref maxY);
                var from = figure.StartPoint;
                foreach (var segment in figure.Segments)
                {
                    if (segment is LineSegment line)
                    {
                        Include(line.Point.Y + offsetY, ref minY, ref maxY);
                        from = line.Point;
                    }
                    else if (segment is QuadraticBezierSegment quadratic)
                    {
                        IncludeQuadraticY(from.Y, quadratic.Point1.Y, quadratic.Point2.Y, offsetY, ref minY, ref maxY);
                        Include(quadratic.Point2.Y + offsetY, ref minY, ref maxY);
                        from = quadratic.Point2;
                    }
                    else if (segment is BezierSegment bezier)
                    {
                        IncludeCubicY(from.Y, bezier.Point1.Y, bezier.Point2.Y, bezier.Point3.Y, offsetY, ref minY, ref maxY);
                        Include(bezier.Point3.Y + offsetY, ref minY, ref maxY);
                        from = bezier.Point3;
                    }
                }
            }
        }

        private static void Include(double y, ref double minY, ref double maxY)
        {
            if (y < minY)
            {
                minY = y;
            }

            if (y > maxY)
            {
                maxY = y;
            }
        }

        private static void IncludeQuadraticY(double p0, double p1, double p2, double offsetY, ref double minY, ref double maxY)
        {
            var denominator = p0 - (2 * p1) + p2;
            if (Math.Abs(denominator) < 1e-12)
            {
                return;
            }

            var t = (p0 - p1) / denominator;
            if (t <= 0 || t >= 1)
            {
                return;
            }

            var y = ((1 - t) * (1 - t) * p0) + (2 * (1 - t) * t * p1) + (t * t * p2);
            Include(y + offsetY, ref minY, ref maxY);
        }

        private static void IncludeCubicY(double p0, double p1, double p2, double p3, double offsetY, ref double minY, ref double maxY)
        {
            var a = -p0 + (3 * p1) - (3 * p2) + p3;
            var b = 2 * (p0 - (2 * p1) + p2);
            var c = p1 - p0;

            if (Math.Abs(a) < 1e-12)
            {
                if (Math.Abs(b) > 1e-12)
                {
                    IncludeCubicYAt(-c / b, p0, p1, p2, p3, offsetY, ref minY, ref maxY);
                }

                return;
            }

            var discriminant = (b * b) - (4 * a * c);
            if (discriminant < 0)
            {
                return;
            }

            var sqrt = Math.Sqrt(discriminant);
            IncludeCubicYAt((-b + sqrt) / (2 * a), p0, p1, p2, p3, offsetY, ref minY, ref maxY);
            IncludeCubicYAt((-b - sqrt) / (2 * a), p0, p1, p2, p3, offsetY, ref minY, ref maxY);
        }

        private static void IncludeCubicYAt(double t, double p0, double p1, double p2, double p3, double offsetY, ref double minY, ref double maxY)
        {
            if (t <= 0 || t >= 1)
            {
                return;
            }

            var mt = 1 - t;
            var y = (mt * mt * mt * p0) + (3 * mt * mt * t * p1) + (3 * mt * t * t * p2) + (t * t * t * p3);
            Include(y + offsetY, ref minY, ref maxY);
        }
    }
}
