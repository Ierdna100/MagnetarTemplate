using BotWorld.wit.Imports.magnetar.bot;
using MagnetarWrapper.Core.Extensions;

namespace MagnetarWrapper.Core;

using Vector = IIoImports.Vector;

/// <summary>
/// Helper debug class. Wraps all debug calls.
/// </summary>
public static class Debug
{
#if (startingFiles == 'example')
    // It is recommended to wrap all debug calls in a preprocessor directive checking
    // for DEBUG to avoid expensive debug calls during gameplay.
#endif
    //-:cnd:noEmit
#if DEBUG
    private static uint defaultTTL = 1;
    private static uint defaultColor = 0xFFFFFF;

    #region DebugData
    public abstract class DebugData
    {
        public uint timeToLive = Debug.defaultTTL;
        public uint color = Debug.defaultColor;

        /// <summary>
        /// Call to actually draw the debug information to the screen.
        /// </summary>
        public abstract void Draw();

        /// <summary>
        /// Set the time to live of the debug call to infinity.
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Inf()
        {
            this.timeToLive = uint.MaxValue;
            return this;
        }

        /// <summary>
        /// Set the time to live of the debug call to <paramref name="timeToLive"/> (in ticks).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData TTL(uint timeToLive)
        {
            this.timeToLive = timeToLive;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to red (rgb(255, 0, 0)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Red()
        {
            this.color = 0xFF0000;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to green (rgb(0, 255, 0)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Green()
        {
            this.color = 0x00FF00;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to blue (rgb(0, 0, 255)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Blue()
        {
            this.color = 0x0000FF;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to white (rgb(255, 255, 255)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData White()
        {
            this.color = 0xFFFFFF;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to cyan (rgb(0, 255, 255)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Cyan()
        {
            this.color = 0x00FFFF;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to magenta (rgb(255, 0, 255)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Magenta()
        {
            this.color = 0xFF00FF;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to yellow (rgb(255, 255, 0)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Yellow()
        {
            this.color = 0xFFFF00;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to orange (rgb(255, 165, 0)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Orange()
        {
            this.color = 0xFFA500;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to gray (rgb(136, 136, 136)).
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Gray()
        {
            this.color = 0x888888;
            return this;
        }

        /// <summary>
        /// Set the color of the debug call to <paramref name="color"/>. Use a hexadecimal representation for
        /// ease of use. The top 8 bits (transparency) are ignored by the game, only the bottom 24 bits 
        /// (red, green, blue) are used.
        /// </summary>
        /// <returns>Self-reference for chained calls.</returns>
        public DebugData Color(uint color)
        {
            this.color = color;
            return this;
        }
    }

    public class DrawPointData(Vector position) : DebugData
    {
        public override void Draw()
        {
            IIoImports.DebugDraw(position.x, position.y, timeToLive, color);
        }
    }

    public class DrawCircleData(Vector position, double radius) : DebugData
    {
        public override void Draw()
        {
            int segmentCount = 32;
            double anglePerSegment = (Math.PI * 2) / segmentCount;
            for (int i = 0; i < segmentCount; i++)
            {
                double angle1 = anglePerSegment * i;
                double angle2 = anglePerSegment * (i + 1);
                Vector point1 = position + IIoImports.Vector.FromAngle(angle1, radius);
                Vector point2 = position + IIoImports.Vector.FromAngle(angle2, radius);
                IIoImports.DebugLine(point1.x, point1.y, point2.x, point2.y, timeToLive, color);
            }
        }
    }

    public class DrawLineData(Vector from, Vector to) : DebugData
    {
        public override void Draw()
        {
            IIoImports.DebugLine(from.x, from.y, to.x, to.y, timeToLive, color);
        }
    }

    public class DrawVectorData(Vector origin, Vector vector) : DebugData
    {
        public override void Draw()
        {
            Vector point2 = vector + origin;
            Vector arrowHeadCenter = IIoImports.Vector.Lerp(origin, point2, 0.97);
            Vector perpendicular = Math.Min(vector.Magnitude * 0.03, 20) * vector.Perpendicular.Normalized;
            Vector point3 = arrowHeadCenter + perpendicular;
            Vector point4 = arrowHeadCenter - perpendicular;
            IIoImports.DebugLine(origin.x, origin.y, point2.x, point2.y, timeToLive, color);
            IIoImports.DebugLine(point2.x, point2.y, point3.x, point3.y, timeToLive, color);
            IIoImports.DebugLine(point2.x, point2.y, point4.x, point4.y, timeToLive, color);
        }
    }

    public class DrawTextData(Vector origin, string? text) : DebugData
    {
        public override void Draw()
        {
            IIoImports.DebugText(origin.x, origin.y, text ?? "null", timeToLive, color);
        }
    }

    public class DrawRelativeTextData(Vector delta, string? text) : DebugData
    {
        public override void Draw()
        {
            IIoImports.DebugTextRelative(delta.x, delta.y, text ?? "null", timeToLive, color);
        }
    }
    #endregion DebugData

    /// <summary>
    /// Set default time to live and color information for each subsequent call.
    /// </summary>
    public static void Defaults(uint timeToLive, uint color)
    {
        Debug.defaultTTL = timeToLive;
        Debug.defaultColor = color;
    }

    /// <summary>
    /// Set default time to live for each subsequent call.
    /// </summary>
    public static void TTL(uint timeToLive)
    {
        Debug.defaultTTL = timeToLive;
    }

    /// <summary>
    /// Set default color for each subsequent call.
    /// </summary>
    public static void Color(uint color)
    {
        Debug.defaultColor = color;
    }

    public static bool DebugEnabled()
    {
        return IIoImports.DebugEnabled();
    }

    public static bool DiagnosticsEnabled()
    {
        return IIoImports.DiagnosticsEnabled();
    }

    /// <summary>
    /// Plot a point on a graph with a given key and value.
    /// </summary>
    public static void Plot(string key, double value)
    {
        IIoImports.DebugPlot(key, value);
    }

    /// <summary>
    /// Draw a point scaled by the replay tool's zoom level automatically.
    /// </summary>
    /// <param name="position">Center of the point.</param>
    /// <returns>Point debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawPointData Point(Vector position)
    {
        return new DrawPointData(position);
    }

    /// <summary>
    /// Draw a point scaled by the replay tool's zoom level automatically.
    /// </summary>
    /// <param name="x">x-center of the point.</param>
    /// <param name="x">y-center of the point.</param>
    /// <returns>Point debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawPointData Point(double x, double y)
    {
        return new DrawPointData(new Vector(x, y));
    }

    /// <summary>
    /// Draw a circle with a radius defined in real space coordinates.
    /// </summary>
    /// <param name="position">Center of the point.</param>
    /// <param name="radius">Radius of the circle.</param>
    /// <returns>Circle debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawCircleData Circle(Vector position, double radius)
    {
        return new DrawCircleData(position, radius);
    }

    /// <summary>
    /// Draw a line in real world coordinates.
    /// </summary>
    /// <param name="from">Origin of the line.</param>
    /// <param name="to">Destination of the line.</param>
    /// <returns>Line debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawLineData Line(Vector from, Vector to)
    {
        return new DrawLineData(from, to);
    }

    /// <summary>
    /// Draw a line in real world coordinates.
    /// </summary>
    /// <param name="from">Origin of the line.</param>
    /// <param name="x2">x-destination of the line.</param>
    /// <param name="y2">y-estination of the line.</param>
    /// <returns>Line debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawLineData Line(Vector from, double x2, double y2)
    {
        return new DrawLineData(from, new Vector(x2, y2));
    }

    /// <summary>
    /// Draw a line in real world coordinates.
    /// </summary>
    /// <param name="x1">x-origin of the line.</param>
    /// <param name="y1">y-origin of the line.</param>
    /// <param name="x2">x-destination of the line.</param>
    /// <param name="y2">y-destination of the line.</param>
    /// <returns>Line debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawLineData Line(double x1, double y1, double x2, double y2)
    {
        return new DrawLineData(new Vector(x1, y1), new Vector(x2, y2));
    }

    /// <summary>
    /// Draw a line in real world coordinates where the tip of the vector has an arrow for direction information.
    /// The origin of the vector will be the craft's position.
    /// </summary>
    /// <param name="vector">Vector to draw.</param>
    /// <returns>Vector debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawVectorData Vector(Vector vector)
    {
        return new DrawVectorData(IIoImports.GetMotion().position.ToVector(), vector);
    }

    /// <summary>
    /// Draw a line in real world coordinates where the tip of the vector has an arrow for direction information.
    /// </summary>
    /// <param name="origin">Origin of vector.</param>
    /// <param name="vector">Vector to draw.</param>
    /// <returns>Vector debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawVectorData Vector(Vector origin, Vector vector)
    {
        return new DrawVectorData(origin, vector);
    }

    /// <summary>
    /// Draw text in the world. Prints "null" if the object is null.
    /// Prints "null" if obj.ToString() is null.
    /// </summary>
    /// <param name="origin">Origin of text.</param>
    /// <param name="obj">Object to stringify and print to the screen.</param>
    /// <returns>Text debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawTextData Text(Vector origin, object obj)
    {
        return new DrawTextData(origin, obj?.ToString());
    }

    /// <summary>
    /// Draw text in the world. Prints "null" if the string is null.
    /// </summary>
    /// <param name="origin">Origin of text.</param>
    /// <param name="text">String to print to the screen.</param>
    /// <returns>Text debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawTextData Text(Vector origin, string? text)
    {
        return new DrawTextData(origin, text);
    }

    /// <summary>
    /// Draw text in the world relative to the craft's position. Prints "null" if the object is null.
    /// Prints "null" if obj.ToString() is null.
    /// </summary>
    /// <param name="delta">Position difference to the craft.</param>
    /// <param name="obj">Object to stringify and print to the screen.</param>
    /// <returns>Text debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawRelativeTextData TextRel(Vector delta, object obj)
    {
        return new DrawRelativeTextData(delta, obj?.ToString());
    }

    /// <summary>
    /// Draw text in the world relative to the craft's position. Prints "null" if the string is null.
    /// </summary>
    /// <param name="delta">Position difference to the craft.</param>
    /// <param name="text">String to print to the screen.</param>
    /// <returns>Text debug call builder. Call <see cref="DebugData.Draw"/> on the returned object 
    /// to actually draw to screen.</returns>
    public static DrawRelativeTextData TextRel(Vector delta, string? text)
    {
        return new DrawRelativeTextData(delta, text);
    }
#endif
    //+:cnd:noEmit
}
