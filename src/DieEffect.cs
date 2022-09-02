using System.Collections.Generic;

namespace MMXOnline;

public class DieEffect : Effect
{
	public float timer = 100f;

	public float spawnCount;

	public List<DieEffectParticles> dieEffects = new List<DieEffectParticles>();

	public float repeatCount;

	public int charNum;

	public DieEffect(Point centerPos, int charNum)
		: base(centerPos)
	{
		this.charNum = charNum;
	}

	public override void update()
	{
		base.update();
		int repeat = 1;
		double repeatPeriod = 0.5;
		timer += Global.spf;
		if ((double)timer > repeatPeriod)
		{
			timer = 0f;
			repeatCount += 1f;
			if (!(repeatCount > (float)repeat))
			{
				DieEffectParticles dieEffect2 = new DieEffectParticles(pos, charNum);
				dieEffects.Add(dieEffect2);
			}
		}
		foreach (DieEffectParticles dieEffect in dieEffects)
		{
			if (!dieEffect.destroyed)
			{
				dieEffect.update();
			}
		}
		if (dieEffects[0].destroyed)
		{
			destroySelf();
		}
	}

	public override void render(float offsetX, float offsetY)
	{
		foreach (DieEffectParticles dieEffect in dieEffects)
		{
			if (!dieEffect.destroyed)
			{
				dieEffect.render(offsetX, offsetY);
			}
		}
	}
}
