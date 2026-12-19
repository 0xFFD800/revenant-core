using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using RevenantCore.Scenes.Spec;

namespace RevenantCore.Graphics.Spec;

/// <summary>
/// A YAML-serializable representation of a 2-dimensional integer rectangle.
/// </summary>
public class RectangleSpec
{
    /// <summary>
    /// The X coordinate of the top-left corner of this rectangle.
    /// </summary>
    public int X { get; set; } = 0;

    /// <summary>
    /// The Y coordinate of the top-left corner of this rectangle.
    /// </summary>
    public int Y { get; set; } = 0;

    /// <summary>
    /// The width of this rectangle.
    /// </summary>
    public int W { get; set; } = 0;

    /// <summary>
    /// The height of this rectangle.
    /// </summary>
    public int H { get; set; } = 0;

    /// <summary>
    /// The rectangle represented by this dataspec.
    /// </summary>
    public Rectangle Data => new(X, Y, W, H);
}

/// <summary>
/// A piece of an animation which expands to one or more frames.
/// </summary>
public abstract class AnimationSpec
{
    /// <summary>
    /// Expands this animation to the frames of which it is composed.
    /// </summary>
    public abstract FrameSpec[] Expand { get; }
}

/// <summary>
/// A YAML-serializable spec representing a single frame of an animation.
/// </summary>
public class FrameSpec : AnimationSpec
{
    /// <summary>
    /// If this is a key into the Sprites dictionary of the parent collection, 
    /// it will be interpreted as the path of that sprite alias; otherwise, it 
    /// will be interpreted as a standalone sprite path.
    /// If it is null, it will be interpreted as the parent collection's default sprite.
    /// </summary>
    public string? Sprite { get; set; }

    /// <summary>
    /// The source area of the sprite to draw on this frame.
    /// This allows multiple frames to point to different areas of the same image.
    /// </summary>
    public RectangleSpec? Source { get; set; }

    /// <summary>
    /// The offset of this sprite when it is drawn.
    /// This allows multiple layers to be drawn without having to take up the same area in the base image.
    /// </summary>
    public Vector2Spec Offset { get; set; } = new();

    public override FrameSpec[] Expand => [this];
}

/// <summary>
/// A spec representing a piece of an animation which cycles through one or more frames several times.
/// </summary>
public class RepeatSpec : AnimationSpec
{
    /// <summary>
    /// The frames to repeat.
    /// </summary>
    public FrameSpec[] Frames { get; set; } = [];

    /// <summary>
    /// How many times to repeat the specified frames.
    /// Negative numbers will result in an error.
    /// </summary>
    public int Times = 1;

    public override FrameSpec[] Expand => [..Enumerable.Repeat(Frames, Times).SelectMany(f => f)];
}

/// <summary>
/// The dataspec for an animation collection, which holds information about a group of 
/// animations which can be referenced by a string ID.
/// </summary>
public class AnimationCollectionSpec
{
    /// <summary>
    /// Aliases for the paths of sprites to be referenced in <see cref="Animations"/>.
    /// Keys should be the sprite aliases, while values should be the corresponding sprite paths
    /// relative to the base directory. 
    /// </summary>
    public Dictionary<string, string> Sprites { get; set; } = [];

    /// <summary>
    /// The collection of animations to load for this collection.
    /// Keys should be the IDs for each animation, while values should be the list of sprites
    /// which compose this animation.
    /// </summary>
    public Dictionary<string, AnimationSpec[]> Animations { get; set; } = [];

    /// <summary>
    /// The number of milliseconds for which to display each frame.
    /// The default is 200 milliseconds, or 5 frames per second.
    /// Since Monogame is set to 60 frames per second, 1000 / MillisPerFrame should evenly 
    /// divide 60 in order to ensure smooth animation.
    /// </summary>
    public int MillisPerFrame { get; set; } = 200;

    /// <summary>
    /// The default sprite name of this collection. If it is found in <see cref="Sprites"/>, 
    /// the path with this key in that dictionary will be used; otherwise, it will
    /// be interpreted as a standalone path.
    /// </summary>
    public string DefaultSprite { get; set; } = "base";

    /// <summary>
    /// The animation to default to if the requested one is not available. If this is null,
    /// an error will be thrown if the requested one is not found.
    /// </summary>
    public string? DefaultAnimation { get; set; }
}
