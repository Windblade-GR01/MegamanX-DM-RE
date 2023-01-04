using System.Collections.Generic;

namespace MMXOnline;

public interface GameObject
{
	string name { get; set; }

	Collider collider { get; }

	void onStart();

	void preUpdate();

	void update();

	void postUpdate();

	void render(float x, float y);

	List<Collider> getAllColliders();

	Shape? getAllCollidersShape();

	void onCollision(CollideData other);

	void netUpdate();
}
