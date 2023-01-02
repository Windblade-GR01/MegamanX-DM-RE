namespace MMXOnline;

public class BubbleSplashProjCharged : Projectile
{
	public Character character;

	public float yPos;

	public float initTime;

	public BubbleSplashProjCharged(Weapon weapon, Point pos, int xDir, Player player, float time, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 75f, 1f, player, "bubblesplash_proj1", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		useGravity = false;
		fadeSprite = "bubblesplash_pop";
		int num = Helpers.randomRange(0, 2);
		if (num == 0)
		{
			changeSprite("bubblesplash_proj2", resetFrame: true);
		}
		if (num == 1)
		{
			changeSprite("bubblesplash_proj3", resetFrame: true);
		}
		character = player.character;
		initTime = time;
		base.time = time;
		sprite.wrapMode = "loop";
		projId = 30;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (character == null || !Global.level.gameObjects.Contains(character) || !(character.player.weapon is BubbleSplash))
		{
			destroySelf();
			return;
		}
		time += Global.spf;
		if (time > 2f)
		{
			time = 0f;
		}
		float x = 20f * MathF.Sin(time * 5f);
		yPos = -15f * time;
		Point newPos = character.pos.addxy(x, yPos);
		changePos(newPos);
	}

	public override void onDestroy()
	{
		if (character != null)
		{
			character.chargedBubbles.Remove(this);
		}
	}
}
