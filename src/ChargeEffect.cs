using System;
using System.Collections.Generic;

namespace MMXOnline;

public class ChargeEffect
{
	public List<Point> origPoints;

	public List<ChargeParticle> chargeParts;

	public bool active;

	public ChargeEffect()
	{
		chargeParts = new List<ChargeParticle>();
		int radius = 24;
		int angle = 0;
		Point point1 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		Point point2 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		Point point3 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		Point point4 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		Point point5 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		Point point6 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		Point point7 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		Point point8 = new Point(Helpers.sind(angle) * (float)radius, Helpers.cosd(angle) * (float)radius);
		angle += 45;
		origPoints = new List<Point> { point1, point2, point3, point4, point5, point6, point7, point8 };
		chargeParts = new List<ChargeParticle>
		{
			new ChargeParticle(point1.clone(), 0f, null),
			new ChargeParticle(point2.clone(), 3f, null),
			new ChargeParticle(point3.clone(), 0f, null),
			new ChargeParticle(point4.clone(), 1.5f, null),
			new ChargeParticle(point5.clone(), -1.5f, null),
			new ChargeParticle(point6.clone(), -3f, null),
			new ChargeParticle(point7.clone(), -1.5f, null),
			new ChargeParticle(point8.clone(), -1.5f, null)
		};
	}

	public void stop()
	{
		active = false;
	}

	public void reset()
	{
		chargeParts[0].time = 0f;
		chargeParts[1].time = 3f;
		chargeParts[2].time = 0f;
		chargeParts[3].time = 1.5f;
		chargeParts[4].time = -1.5f;
		chargeParts[5].time = -3f;
		chargeParts[6].time = -1.5f;
		chargeParts[7].time = -1.5f;
	}

	public void update(float chargeLevel, bool useGreenCharge = true)
	{
		active = true;
		for (int i = 0; i < chargeParts.Count; i++)
		{
			ChargeParticle part = chargeParts[i];
			if (part.time > 0f)
			{
				part.pos.x = Helpers.moveTo(part.pos.x, 0f, Global.spf * 70f);
				part.pos.y = Helpers.moveTo(part.pos.y, 0f, Global.spf * 70f);
			}
			string chargePart = "charge_part_" + chargeLevel;
			if (!useGreenCharge && chargeLevel >= 4) {
				chargePart = "hypercharge_part_1";
			}
			part.changeSprite(chargePart, resetFrame: true);
			part.time += Global.spf * 20f;
			if (part.time > 3f)
			{
				part.time = -3f;
				part.pos.x = origPoints[i].x;
				part.pos.y = origPoints[i].y;
			}
		}
	}

	public void render(Point centerPos)
	{
		for (int i = 0; i < chargeParts.Count; i++)
		{
			ChargeParticle part = chargeParts[i];
			if (!active)
			{
				part.sprite.visible = false;
			}
			else if (part.time > 0f)
			{
				part.sprite.visible = true;
				float x = centerPos.x + part.pos.x;
				float y = centerPos.y + part.pos.y;
				float halfWidth = 10f;
				Rect rect = new Rect(x - halfWidth, y - halfWidth, x + halfWidth, y + halfWidth);
				Rect camRect = new Rect(Global.level.camX, Global.level.camY, Global.level.camX + (float)Global.viewScreenW, Global.level.camY + (float)Global.viewScreenH);
				if (rect.overlaps(camRect))
				{
					part.sprite.draw((int)Math.Round(part.time), x, y, 1, 1, null, 1f, 1f, 1f, 2000000L);
				}
			}
			else
			{
				part.sprite.visible = false;
			}
		}
	}

	public void destroy()
	{
		foreach (ChargeParticle chargePart in chargeParts)
		{
			chargePart.destroySelf();
		}
	}
}
