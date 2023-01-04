using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class Geometry : GameObject
{
	public string name { get; set; }

	public Collider collider { get; set; }

	public Geometry(string name, List<Point> points)
	{
		this.name = name;
		collider = new Collider(points, isTrigger: false, null, isClimbable: true, isStatic: true, HitboxFlag.Hitbox, new Point(0f, 0f));
	}

	public virtual void preUpdate()
	{
	}

	public virtual void update()
	{
	}

	public virtual void netUpdate()
	{
	}

	public virtual void render(float x, float y)
	{
		if (Global.showHitboxes && !(this is BackwallZone))
		{
			DrawWrappers.DrawPolygon(collider.shape.clone(x, y).points, new Color(0, 0, byte.MaxValue, 128), fill: true, 1000100L);
		}
		if (Global.showAIDebug && this is JumpZone)
		{
			DrawWrappers.DrawPolygon(collider.shape.clone(x, y).points, new Color(0, 0, byte.MaxValue, 128), fill: true, 1000100L);
		}
	}

	public virtual void onCollision(CollideData other)
	{
	}

	public void onStart()
	{
	}

	public void postUpdate()
	{
	}

	public List<Collider> getAllColliders()
	{
		if (collider != null)
		{
			return new List<Collider> { collider };
		}
		return new List<Collider>();
	}

	public Shape? getAllCollidersShape()
	{
		return collider?.shape;
	}
}
