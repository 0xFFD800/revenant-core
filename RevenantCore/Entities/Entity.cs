using Microsoft.Xna.Framework;
using RevenantCore.Entities.Spec;
using RevenantCore.Graphics;
using RevenantCore.Scenes;
using RevenantCore.Scenes.Spec;
using RevenantCore.Util;

namespace RevenantCore.Entities;

/// <summary>
/// A collideable object which handles its own dynamic behavior and drawing behavior.
/// </summary>
/// <param name="spec">The spec defining data for this entity.</param>
/// <param name="core">The core which will load data for this entity.</param>
public class Entity(EntitySpec spec, Core core) : ICollideable, ITickable, IVisible
{
    private OneShotAnimation? animation;
    private Vector3 bounds = spec.Bounds.Data;
    protected readonly AnimationCollection anims = core.LoadAnimationCollection(spec.Animations);


    /// <summary>
    /// The agent which controls this entity's behavior.
    /// </summary>
    public IAgent Agent { get; set; } = spec.Agent.Create();

    protected string Animation => animation?.Key ?? Agent.Animation;
    public BoundingBox CollisionBox => new(
        Position - new Vector3(bounds.X / 2, 0, bounds.Z / 2),
        Position + new Vector3(bounds.X / 2, bounds.Y, bounds.Z / 2));
    public MaterialSpec Material => spec.Material;
    public Vector3 Acceleration { get; set; } = new();
    public Vector3 Velocity { get; set; } = new();
    public Vector3 Position { get; set; } = new();
    public bool IsDead { get; set; } = false;
    public DrawLayer Layer => spec.Layer;
    public float Z => Position.Z;

    public string ID => spec.Id;

    public InteractionType[] Interactions => Agent.Interactions;

    public virtual void Animate(string key, Scene scene, FrameTime time)
    {
        animation = new(anims, key);
        animation.Create(scene, time);
    }

    public virtual void Create(Scene scene, FrameTime time)
    {
        Agent.Create(scene, time);
    }

    public virtual void Draw(View view, Camera camera)
    {
        view.Screen.Draw(GetFrame(view.Time)
            .SetBase(camera.Project(Position))
            .RotateAroundCenter());
    }

    public void Glean(Scene scene, FrameTime time)
    {
        Agent.Glean(scene, time);
        animation.Glean(scene, time);
    }

    public void Tick(Scene scene, FrameTime time)
    {
        Agent.Apply(this, scene, time);
        animation?.Tick(scene, time);
        if (animation?.IsDead ?? false)
        {
            animation.Glean(scene, time);
            animation = null;
        }
    }

    protected FrameTime GetAnimTime(FrameTime sceneTime) => animation?.GetTime(sceneTime) ?? sceneTime; 

    /// <summary>
    /// Selects the current gameplay frame to draw based on the in-game time.
    /// </summary>
    /// <param name="time">The current in-game time.</param>
    /// <returns>The frame to draw at the current time.</returns>
    public virtual Drawable GetFrame(FrameTime time) => anims.GetFrame(Animation, GetAnimTime(time));
}