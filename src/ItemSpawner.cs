using System;

namespace MMXOnline;

public class ItemSpawner
{
	public Point pos;

	public float respawnTime;

	public float time;

	public Type itemType;

	public GameObject currentItem;

	public int id;

	public static int autoIncId = 1;

	public int rideArmorType;

	public int xDir;

	public ItemSpawner(Point pos, Type itemType, int rideArmorType, float respawnTime, int xDir)
	{
		this.pos = pos;
		this.itemType = itemType;
		this.respawnTime = respawnTime;
		this.rideArmorType = rideArmorType;
		this.xDir = xDir;
		id = autoIncId++;
		time = respawnTime + 0.1f;
	}

	public void raUpdate()
	{
		if (!Global.isHost)
		{
			return;
		}
		foreach (GameObject gameObject in Global.level.gameObjects)
		{
			if (gameObject is RideArmor ra && ra.isNeutral && ra.neutralId == id)
			{
				time = 0f;
				return;
			}
		}
		time += Global.spf;
		if (Global.level.levelData.isTraining())
		{
			respawnTime = 1f;
		}
		if (time > respawnTime)
		{
			time = 0f;
			new RideArmor(Global.level.mainPlayer, pos.clone(), rideArmorType, id, Global.level.mainPlayer.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true).xDir = xDir;
		}
	}

	public void update()
	{
		if (itemType == typeof(RideArmor))
		{
			raUpdate();
		}
		else
		{
			if (!Global.isHost || (Global.level.isTraining() && !Global.spawnTrainingHealth && (itemType == typeof(LargeAmmoPickup) || itemType == typeof(SmallAmmoPickup) || itemType == typeof(LargeHealthPickup) || itemType == typeof(SmallHealthPickup))))
			{
				return;
			}
			if (Global.level.hasGameObject(currentItem))
			{
				time = 0f;
				return;
			}
			time += Global.spf;
			if (Global.level.levelData.isTraining())
			{
				respawnTime = 1f;
			}
			if (time > respawnTime)
			{
				time = 0f;
				if (itemType == typeof(LargeAmmoPickup))
				{
					currentItem = new LargeAmmoPickup(Global.level.mainPlayer, pos.clone(), Global.level.mainPlayer.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
				}
				else if (itemType == typeof(SmallAmmoPickup))
				{
					currentItem = new SmallAmmoPickup(Global.level.mainPlayer, pos.clone(), Global.level.mainPlayer.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
				}
				else if (itemType == typeof(LargeHealthPickup))
				{
					currentItem = new LargeHealthPickup(Global.level.mainPlayer, pos.clone(), Global.level.mainPlayer.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
				}
				else if (itemType == typeof(SmallHealthPickup))
				{
					currentItem = new SmallHealthPickup(Global.level.mainPlayer, pos.clone(), Global.level.mainPlayer.getNextActorNetId(), ownedByLocalPlayer: true, sendRpc: true);
				}
			}
		}
	}
}
