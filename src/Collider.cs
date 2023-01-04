using System.Collections.Generic;

namespace MMXOnline;

public class Collider
{
	public Shape _shape;

	public bool isTrigger;

	public bool wallOnly = true;

	public bool isClimbable = true;

	public Actor actor;

	public Point offset;

	public bool isStatic;

	public bool disabled;

	public string name;

	public string originalSprite;

	public int flag;

	public Shape shape
	{
		get
		{
			Point offset = new Point(0f, 0f);
			if (actor != null)
			{
				Rect rect = _shape.getRect();
				offset = actor.sprite.getAlignOffsetHelper(rect, this.offset, actor.xDir, actor.yDir); 
				offset.x += actor.pos.x;
				offset.y += actor.pos.y;
			}
			return _shape.clone(offset.x, offset.y);
		}
	}

	public bool isAttack()
	{
		if (flag != 0)
		{
			return flag == 2;
		}
		return true;
	}

	public bool isHurtBox()
	{
		if (flag != 1)
		{
			return flag == 2;
		}
		return true;
	}

	public Collider(List<Point> points, bool isTrigger, Actor actor, bool isClimbable, bool isStatic, HitboxFlag flag, Point offset)
	{
		_shape = new Shape(points);
		this.isTrigger = isTrigger;
		this.actor = actor;
		this.isClimbable = isClimbable;
		this.isStatic = isStatic;
		this.flag = (int)flag;
		this.offset = offset;
	}

	public bool isCollidingWith(Collider other)
	{
		if (other == null)
		{
			return false;
		}
		return shape.intersectsShape(other.shape) != null;
	}

	public Collider clone()
	{
		Collider obj = (Collider)MemberwiseClone();
		obj._shape = _shape.clone(0f, 0f);
		return obj;
	}
}
